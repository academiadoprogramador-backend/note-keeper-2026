using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.TestesIntegracao.Infraestrutura;

namespace NoteKeeper.TestesIntegracao.Web;

/// <summary>
/// Testa a experiência visual: cards post-it, ícones, acessibilidade e datas.
/// </summary>
[TestClass]
public sealed class ExperienciaUsuarioTestes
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
    public async Task ObterNotas_ComNota_DeveRenderizarCardsPostItSemTabela()
    {
        // Organizar
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Revisar proposta",
            PrioridadeNota.Alta);

        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "grade-notas");
        StringAssert.Contains(html, "nota-card");
        StringAssert.Contains(html, "nota-card--alta");
        Assert.IsFalse(html.Contains("<table", StringComparison.OrdinalIgnoreCase));
        StringAssert.Contains(html, "nota-card__acoes");
        StringAssert.Contains(html, "material-symbols-outlined");
        StringAssert.Contains(html, ">visibility</span>");
        StringAssert.Contains(html, ">edit</span>");
        StringAssert.Contains(html, ">delete</span>");
        StringAssert.Contains(html, "aria-hidden=\"true\"");
        StringAssert.Contains(html, "title=\"Ver\"");
        StringAssert.Contains(html, "aria-label=\"Ver\"");
        StringAssert.Contains(html, "title=\"Editar\"");
        StringAssert.Contains(html, "aria-label=\"Editar\"");
        StringAssert.Contains(html, "title=\"Excluir\"");
        StringAssert.Contains(html, "aria-label=\"Excluir\"");
        Assert.IsFalse(html.Contains("<span>Ver</span>"));
        Assert.IsFalse(html.Contains("<span>Editar</span>"));
    }

    [TestMethod]
    public async Task ObterLixeira_ComNota_DeveRenderizarCardsPostItSemTabela()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota excluída",
            PrioridadeNota.Media);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var resposta = await _cliente.GetAsync("/lixeira");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "grade-notas");
        StringAssert.Contains(html, "nota-card--media");
        Assert.IsFalse(html.Contains("<table", StringComparison.OrdinalIgnoreCase));
        StringAssert.Contains(html, "nota-card__acoes");
        StringAssert.Contains(html, ">restore_from_trash</span>");
        StringAssert.Contains(html, ">delete_forever</span>");
        StringAssert.Contains(html, "title=\"Restaurar\"");
        StringAssert.Contains(html, "aria-label=\"Restaurar\"");
        StringAssert.Contains(html, "title=\"Excluir definitivamente\"");
        StringAssert.Contains(html, "aria-label=\"Excluir definitivamente\"");
        StringAssert.Contains(html, "Excluída em");
    }

    [TestMethod]
    public async Task ObterCategorias_ComCategoria_DeveManterTabelaComCaption()
    {
        // Organizar
        await DadosTeste.AdicionarCategoriaAsync(_banco.Contexto, "Trabalho");

        // Agir
        using var resposta = await _cliente.GetAsync("/categorias");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "<table");
        StringAssert.Contains(html, "<caption");
        StringAssert.Contains(html, "Categorias cadastradas");
        StringAssert.Contains(html, "title=\"Editar\"");
        StringAssert.Contains(html, "aria-label=\"Editar\"");
        StringAssert.Contains(html, "title=\"Excluir\"");
        StringAssert.Contains(html, "aria-label=\"Excluir\"");
        StringAssert.Contains(html, ">edit</span>");
        StringAssert.Contains(html, ">delete</span>");
    }

    [TestMethod]
    public async Task ObterNotas_DeveExibirLinkDeSaltoMainENavegacaoAcessivel()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "href=\"#conteudo\"");
        StringAssert.Contains(html, "id=\"conteudo\"");
        StringAssert.Contains(html, "aria-label=\"Navegação principal\"");
        StringAssert.Contains(html, "aria-current=\"page\"");
        StringAssert.Contains(html, "Pular para o conteúdo");
    }

    [TestMethod]
    public async Task ObterNotas_DeveCarregarMaterialSymbolsLocal()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);
        using var respostaCss = await _cliente.GetAsync("/css/design-system.css");
        var css = await respostaCss.Content.ReadAsStringAsync();
        using var respostaFonte = await _cliente.GetAsync(
            "/lib/material-symbols/material-symbols-outlined.woff2");
        var fonte = await respostaFonte.Content.ReadAsByteArrayAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "material-symbols-outlined");
        StringAssert.Contains(html, "/css/design-system.css");
        StringAssert.Contains(html, "/lib/material-symbols/material-symbols-outlined.woff2");
        Assert.AreEqual(HttpStatusCode.OK, respostaCss.StatusCode);
        StringAssert.Contains(css, "Material Symbols Outlined");
        StringAssert.Contains(css, "../lib/material-symbols/material-symbols-outlined.woff2");
        Assert.AreEqual(HttpStatusCode.OK, respostaFonte.StatusCode);
        Assert.IsTrue(fonte.Length > 1_000, "A fonte de ícones deve ser servida localmente.");
        Assert.IsFalse(html.Contains("bootstrap-icons", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(html.Contains("cdn.jsdelivr.net", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(html.Contains("unpkg.com", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(html.Contains("cdnjs.cloudflare.com", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public async Task AssetsLocais_DevemConterRegrasDeRevelacaoDasAcoesDosCards()
    {
        // Agir
        using var respostaCss = await _cliente.GetAsync("/css/site.css");
        var css = await respostaCss.Content.ReadAsStringAsync();
        using var respostaJs = await _cliente.GetAsync("/js/site.js");
        var js = await respostaJs.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, respostaCss.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, respostaJs.StatusCode);
        StringAssert.Contains(css, "nota-card__acoes");
        StringAssert.Contains(css, ":focus-within");
        StringAssert.Contains(css, "nota-card--selecionado");
        StringAssert.Contains(css, "@media (hover: hover)");
        StringAssert.Contains(css, "prefers-reduced-motion: reduce");
        StringAssert.Contains(js, "nota-card--selecionado");
        StringAssert.Contains(js, "Escape");
        StringAssert.Contains(js, "matchMedia");
    }

    [TestMethod]
    public async Task ObterNotas_SemNotas_DeveExibirEstadoVazioComIcones()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "estado-vazio");
        StringAssert.Contains(html, ">description</span>");
        StringAssert.Contains(html, ">add_circle</span>");
        StringAssert.Contains(html, "Criar nota");
    }

    [TestMethod]
    public async Task ObterDetalhes_ComFusoDeSaoPaulo_DeveConverterData()
    {
        // Organizar
        var dataUtc = new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc);
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota com data",
            PrioridadeNota.Alta,
            dataUtc);

        using var fabrica = new FabricaWebTestes(
            _banco.ConnectionString,
            "America/Sao_Paulo");
        using var cliente = fabrica.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        // Agir
        using var resposta = await cliente.GetAsync($"/notas/{nota.Id}");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "10/01/2026 09:00");
    }

    [TestMethod]
    public async Task ObterLixeira_ComFusoDeSaoPaulo_DeveConverterDataDeExclusao()
    {
        // Organizar
        var dataUtc = new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc);
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota na lixeira com data",
            PrioridadeNota.Media,
            dataUtc);
        nota.MoverParaLixeira(dataUtc);
        await _banco.Contexto.SaveChangesAsync();

        using var fabrica = new FabricaWebTestes(
            _banco.ConnectionString,
            "America/Sao_Paulo");
        using var cliente = fabrica.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        // Agir
        using var resposta = await cliente.GetAsync("/lixeira");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "10/01/2026 09:00");
    }

    [TestMethod]
    public async Task EnviarFormularioInvalido_DeveExibirResumoAcessivelEPreservarDados()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/notas/nova",
            new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>(
                    AntiforgeryTestesHelper.NomeCampo,
                    token),
                new KeyValuePair<string, string>("Titulo", "   "),
                new KeyValuePair<string, string>(
                    "Descricao",
                    "Descrição preservada"),
                new KeyValuePair<string, string>("Prioridade", "Alta")
            ]));
        var html = await resposta.Content.ReadAsStringAsync();
        var texto = WebUtility.HtmlDecode(html);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "validation-summary-errors");
        StringAssert.Contains(html, "role=\"alert\"");
        StringAssert.Contains(html, "aria-describedby=\"Titulo-erro\"");
        StringAssert.Contains(html, ">check</span>");
        StringAssert.Contains(html, ">close</span>");
        StringAssert.Contains(html, "<span>Salvar</span>");
        StringAssert.Contains(html, "<span>Cancelar</span>");
        StringAssert.Contains(texto, "Descrição preservada");
        StringAssert.Contains(texto, "Informe o título.");
    }

    private static async Task<string> LerHtmlAsync(HttpResponseMessage resposta)
    {
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);

        return await resposta.Content.ReadAsStringAsync();
    }
}
