using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.TestesIntegracao.Infraestrutura;

namespace NoteKeeper.TestesIntegracao.Web;

/// <summary>
/// Testa a barra lateral de navegação, o acionador do offcanvas, os filtros
/// contextuais de notas e o fallback sem JavaScript.
/// </summary>
[TestClass]
public sealed class NavegacaoLateralTestes
{
    private BancoTeste _banco = null!;
    private FabricaWebTestes _fabrica = null!;
    private HttpClient _cliente = null!;

    [TestInitialize]
    public async Task Inicializar()
    {
        _banco = await SqlServerTestesFixture.CriarBancoAsync();
        _fabrica = new FabricaWebTestes(_banco.ConnectionString);
        _cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [TestCleanup]
    public async Task Limpar()
    {
        _cliente.Dispose();
        _fabrica.Dispose();
        await _banco.DisposeAsync();
    }

    [TestMethod]
    public async Task ObterNotas_DeveRenderizarBarraLateralComLinksEAreaAtiva()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "id=\"menu-lateral\"");
        StringAssert.Contains(html, "offcanvas-lg");
        StringAssert.Contains(html, "offcanvas-start");
        StringAssert.Contains(html, "aria-labelledby=\"titulo-menu-lateral\"");
        StringAssert.Contains(html, "aria-label=\"Navegação principal\"");
        StringAssert.Contains(html, "href=\"/notas\"");
        StringAssert.Contains(html, "href=\"/categorias\"");
        StringAssert.Contains(html, "href=\"/lixeira\"");
        StringAssert.Contains(html, ">description</span>");
        StringAssert.Contains(html, ">label</span>");
        StringAssert.Contains(html, ">delete</span>");
        StringAssert.Contains(html, "menu-lateral__link active");
        Assert.AreEqual(1, ContarOcorrencias(html, "aria-current=\"page\""));
    }

    [TestMethod]
    public async Task ObterCategorias_DeveMarcarCategoriasComoAreaAtiva()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/categorias");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "menu-lateral__link active");
        Assert.AreEqual(1, ContarOcorrencias(html, "aria-current=\"page\""));
        StringAssert.Matches(
            html,
            new Regex("aria-current=\"page\"[^>]*href=\"/categorias\""));
    }

    [TestMethod]
    public async Task ObterLixeira_DeveMarcarLixeiraComoAreaAtiva()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/lixeira");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "menu-lateral__link active");
        Assert.AreEqual(1, ContarOcorrencias(html, "aria-current=\"page\""));
        StringAssert.Matches(
            html,
            new Regex("aria-current=\"page\"[^>]*href=\"/lixeira\""));
    }

    [TestMethod]
    public async Task ObterNotas_NaoDeveDuplicarLinksDeFuncionalidadeNaBarraSuperior()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        var inicioBarra = html.IndexOf("<header", StringComparison.Ordinal);
        var fimBarra = html.IndexOf("</header>", StringComparison.Ordinal);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        Assert.IsTrue(inicioBarra >= 0 && fimBarra > inicioBarra);

        var barraSuperior = html[inicioBarra..fimBarra];
        Assert.IsFalse(barraSuperior.Contains("href=\"/notas\""));
        Assert.IsFalse(barraSuperior.Contains("href=\"/categorias\""));
        Assert.IsFalse(barraSuperior.Contains("href=\"/lixeira\""));
        StringAssert.Contains(barraSuperior, "id=\"alternar-tema\"");
        StringAssert.Contains(barraSuperior, "id=\"alternar-menu\"");
    }

    [TestMethod]
    public async Task ObterNotas_DeveRenderizarAcionadorEOffcanvasAcessiveis()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "data-bs-toggle=\"offcanvas\"");
        StringAssert.Contains(html, "data-bs-target=\"#menu-lateral\"");
        StringAssert.Contains(html, "aria-controls=\"menu-lateral\"");
        StringAssert.Contains(html, "aria-expanded=\"false\"");
        StringAssert.Contains(html, "aria-label=\"Abrir menu de navegação\"");
        StringAssert.Contains(html, "aria-label=\"Fechar menu\"");
        StringAssert.Contains(html, "id=\"titulo-menu-lateral\"");
    }

    [TestMethod]
    public async Task ObterNotas_DeveConterFallbackSemJavaScript()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "<noscript");
        StringAssert.Contains(html, ".app-menu-lateral");
        StringAssert.Contains(html, ".app-alternar-menu");
    }

    [TestMethod]
    public async Task ObterNotas_DeveExibirFiltrosDentroDaBarraLateral()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        var inicioMenu = html.IndexOf("id=\"menu-lateral\"", StringComparison.Ordinal);
        var inicioFiltros = html.IndexOf("id=\"filtros-notas\"", StringComparison.Ordinal);
        var fimMenu = html.IndexOf("</aside>", StringComparison.Ordinal);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        Assert.IsTrue(inicioMenu >= 0 && inicioFiltros > inicioMenu);
        Assert.IsTrue(fimMenu > inicioFiltros);
        StringAssert.Contains(html, "menu-lateral__categorias");
        StringAssert.Contains(html, "menu-lateral__categoria");
        StringAssert.Contains(html, "Todas as categorias");
        StringAssert.Contains(html, "menu-lateral__prioridades");
        StringAssert.Contains(html, "menu-lateral__prioridade");
        StringAssert.Contains(html, "nota-prioridade-alta");
        StringAssert.Contains(html, "nota-prioridade-media");
        StringAssert.Contains(html, "nota-prioridade-baixa");
        StringAssert.Contains(html, "Limpar filtros");
        Assert.IsFalse(Regex.IsMatch(html, "<select"));
        Assert.IsFalse(Regex.IsMatch(html, ">Filtrar<"));
        Assert.IsFalse(html.Contains("card card-body mb-4"));
    }

    [TestMethod]
    public async Task ObterNotas_ComFiltro_DevePreservarSelecaoNaBarraLateral()
    {
        // Organizar
        var trabalho = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/notas?categoriaId={trabalho.Id}&prioridade=Alta");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Matches(
            html,
            new Regex($"menu-lateral__categoria active[^>]*categoriaId={trabalho.Id}"));
        StringAssert.Contains(html, "aria-current=\"true\"");
        StringAssert.Matches(
            html,
            new Regex("menu-lateral__prioridade active[^>]*prioridade=Alta"));
    }

    [TestMethod]
    public async Task ObterNotas_DeveOrdenarCategoriasPorQuantidadeDeNotasAtivas()
    {
        // Organizar
        var trabalho = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var pessoal = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Pessoal");
        var estudos = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Estudos");

        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Trabalho 1", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Trabalho 2", PrioridadeNota.Media,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Trabalho 3", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Pessoal 1", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, pessoal);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Pessoal 2", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc, pessoal);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Estudos 1", PrioridadeNota.Media,
            DadosTeste.AgoraUtc, estudos);

        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        var indiceTrabalho = html.IndexOf(
            $"categoriaId={trabalho.Id}", StringComparison.Ordinal);
        var indicePessoal = html.IndexOf(
            $"categoriaId={pessoal.Id}", StringComparison.Ordinal);
        var indiceEstudos = html.IndexOf(
            $"categoriaId={estudos.Id}", StringComparison.Ordinal);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        Assert.IsTrue(indiceTrabalho >= 0);
        Assert.IsTrue(indicePessoal > indiceTrabalho);
        Assert.IsTrue(indiceEstudos > indicePessoal);
        StringAssert.Contains(html, "menu-lateral__categoria-contagem");
    }

    [TestMethod]
    public async Task ObterTelasDeNota_ForaDaListagem_NaoDevemExibirFiltros()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota para navegação",
            PrioridadeNota.Media);

        var rotas = new[]
        {
            "/notas/nova",
            $"/notas/{nota.Id}",
            $"/notas/{nota.Id}/editar",
            $"/notas/{nota.Id}/excluir"
        };

        foreach (var rota in rotas)
        {
            // Agir
            using var resposta = await _cliente.GetAsync(rota);
            var html = await LerHtmlAsync(resposta);

            // Verificar
            Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode, rota);
            StringAssert.Contains(html, "id=\"menu-lateral\"", rota);
            Assert.IsFalse(
                html.Contains("id=\"filtros-notas\""),
                $"A rota {rota} não deve exibir os filtros.");
        }
    }

    private static async Task<string> LerHtmlAsync(HttpResponseMessage resposta)
    {
        return await resposta.Content.ReadAsStringAsync();
    }

    private static int ContarOcorrencias(string texto, string valor)
    {
        var total = 0;
        var indice = 0;

        while ((indice = texto.IndexOf(valor, indice, StringComparison.Ordinal)) >= 0)
        {
            total++;
            indice += valor.Length;
        }

        return total;
    }
}
