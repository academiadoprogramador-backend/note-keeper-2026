using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.TestesIntegracao.Infraestrutura;

namespace NoteKeeper.TestesIntegracao.Web;

/// <summary>
/// Testa as rotas, formulários e mensagens da área de categorias.
/// </summary>
[TestClass]
public sealed class CategoriasControllerTestes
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
    public async Task ObterIndex_SemCategorias_DeveExibirEstadoVazioENavegacaoAtiva()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/categorias");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Nenhuma categoria cadastrada");
        StringAssert.Contains(html, "Criar primeira categoria");
        StringAssert.Contains(html, "menu-lateral__link active");
        StringAssert.Contains(html, "aria-current=\"page\"");
        StringAssert.Contains(html, "id=\"alternar-menu\"");
        StringAssert.Contains(html, ">Notas</span>");
        Assert.AreEqual(1, Regex.Matches(html, "menu-lateral__link active").Count);
    }

    [TestMethod]
    public async Task ObterIndex_ComNotasAtivasENaLixeira_DeveContarApenasAtivas()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto,
            "Trabalho");

        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota ativa 1",
            PrioridadeNota.Alta,
            DadosTeste.AgoraUtc,
            categoria);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota ativa 2",
            PrioridadeNota.Media,
            DadosTeste.AgoraUtc,
            categoria);

        var naLixeira = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota na lixeira",
            PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc,
            categoria);
        naLixeira.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var resposta = await _cliente.GetAsync("/categorias");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Notas ativas");
        StringAssert.Matches(
            html,
            new Regex(@"Trabalho</td>\s*<td>\s*2\s*</td>"));
    }

    [TestMethod]
    public async Task ObterIndex_ComCategoriaSemNotasAtivas_DeveExibirZero()
    {
        // Organizar
        await DadosTeste.AdicionarCategoriaAsync(_banco.Contexto, "Trabalho");

        // Agir
        using var resposta = await _cliente.GetAsync("/categorias");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Matches(
            html,
            new Regex(@"Trabalho</td>\s*<td>\s*0\s*</td>"));
    }

    [TestMethod]
    public async Task ObterIndex_ComCategorias_DeveListarEmOrdemAlfabetica()
    {
        // Organizar
        await DadosTeste.AdicionarCategoriaAsync(_banco.Contexto, "Trabalho");
        await DadosTeste.AdicionarCategoriaAsync(_banco.Contexto, "Estudos");
        await DadosTeste.AdicionarCategoriaAsync(_banco.Contexto, "Pessoal");

        // Agir
        using var resposta = await _cliente.GetAsync("/categorias");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        Assert.IsTrue(html.IndexOf("Estudos") < html.IndexOf("Pessoal"));
        Assert.IsTrue(html.IndexOf("Pessoal") < html.IndexOf("Trabalho"));
        StringAssert.Contains(html, "Editar");
        StringAssert.Contains(html, "Excluir");
    }

    [TestMethod]
    public async Task Criar_ComTituloValido_DeveRedirecionarEExibirMensagem()
    {
        // Organizar
        var respostaFormulario = await _cliente.GetAsync("/categorias/nova");
        var htmlFormulario = await LerHtmlAsync(respostaFormulario);
        var token = AntiforgeryTestesHelper.ExtrairToken(htmlFormulario);

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/categorias/nova",
            CriarFormulario(("Titulo", "  Trabalho   Remoto  "), token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual("/categorias", resposta.Headers.Location?.ToString());

        using var respostaLista = await _cliente.GetAsync("/categorias");
        var htmlLista = await LerHtmlAsync(respostaLista);

        StringAssert.Contains(htmlLista, "Trabalho Remoto");
        StringAssert.Contains(htmlLista, "Categoria criada com sucesso.");

        using var segundaLista = await _cliente.GetAsync("/categorias");
        Assert.IsFalse(
            (await LerHtmlAsync(segundaLista))
                .Contains("Categoria criada com sucesso."));

        await using var contexto = _banco.CriarContexto();
        var categoria = await contexto.Categorias
            .AsNoTracking()
            .SingleAsync();

        Assert.AreEqual("Trabalho Remoto", categoria.Titulo);
        Assert.AreEqual(DateTimeKind.Utc, categoria.CriadaEm.Kind);
        Assert.AreEqual(DateTimeKind.Utc, categoria.AtualizadaEm.Kind);
    }

    [TestMethod]
    public async Task Criar_ComTituloVazio_DeveReexibirFormularioComErro()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/categorias/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/categorias/nova",
            CriarFormulario(("Titulo", string.Empty), token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            await LerHtmlAsync(resposta),
            "Informe o título.");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task Criar_ComTituloAcimaDoLimite_DeveReexibirFormularioComErro()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/categorias/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/categorias/nova",
            CriarFormulario(("Titulo", new string('a', 61)), token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            await LerHtmlAsync(resposta),
            "O título deve ter no máximo 60 caracteres.");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task Criar_ComTituloDuplicado_DeveReexibirFormularioComConflito()
    {
        // Organizar
        await DadosTeste.AdicionarCategoriaAsync(_banco.Contexto, "Trabalho");
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/categorias/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/categorias/nova",
            CriarFormulario(("Titulo", "trabalho"), token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            await LerHtmlAsync(resposta),
            "Já existe uma categoria com este título.");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(1, await contexto.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task Editar_ComCategoriaInexistente_DeveRetornar404()
    {
        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/categorias/{Guid.NewGuid()}/editar");

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [TestMethod]
    public async Task Editar_ComTituloValido_DeveAtualizarERedirecionar()
    {
        // Organizar
        var criadaEm = DadosTeste.AgoraUtc.AddDays(-1);
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto,
            "Trabalho",
            criadaEm);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota vinculada",
            PrioridadeNota.Alta,
            DadosTeste.AgoraUtc,
            categoria);

        var respostaFormulario = await _cliente.GetAsync(
            $"/categorias/{categoria.Id}/editar");
        var htmlFormulario = await LerHtmlAsync(respostaFormulario);
        var token = AntiforgeryTestesHelper.ExtrairToken(htmlFormulario);

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/categorias/{categoria.Id}/editar",
            CriarFormulario(("Titulo", "Trabalho Remoto"), token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual("/categorias", resposta.Headers.Location?.ToString());

        using var respostaLista = await _cliente.GetAsync("/categorias");
        StringAssert.Contains(
            await LerHtmlAsync(respostaLista),
            "Categoria atualizada com sucesso.");

        await using var contexto = _banco.CriarContexto();
        var atualizada = await contexto.Categorias
            .AsNoTracking()
            .SingleAsync(c => c.Id == categoria.Id);

        Assert.AreEqual("Trabalho Remoto", atualizada.Titulo);
        Assert.AreEqual(criadaEm, atualizada.CriadaEm);
        Assert.IsTrue(atualizada.AtualizadaEm > criadaEm);
        Assert.AreEqual(
            1,
            await contexto.NotaCategorias.CountAsync(
                notaCategoria => notaCategoria.CategoriaId == categoria.Id));
    }

    [TestMethod]
    public async Task Editar_ComTituloDeOutraCategoria_DeveReexibirConflito()
    {
        // Organizar
        await DadosTeste.AdicionarCategoriaAsync(_banco.Contexto, "Trabalho");
        var estudos = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto,
            "Estudos");

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            $"/categorias/{estudos.Id}/editar");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/categorias/{estudos.Id}/editar",
            CriarFormulario(("Titulo", "trabalho"), token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            await LerHtmlAsync(resposta),
            "Já existe uma categoria com este título.");

        await using var contexto = _banco.CriarContexto();
        var categoria = await contexto.Categorias
            .AsNoTracking()
            .SingleAsync(c => c.Id == estudos.Id);

        Assert.AreEqual("Estudos", categoria.Titulo);
    }

    [TestMethod]
    public async Task Editar_ComCategoriaInexistenteNoPost_DeveRetornar404()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/categorias/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/categorias/{Guid.NewGuid()}/editar",
            CriarFormulario(("Titulo", "Trabalho"), token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [TestMethod]
    public async Task ObterExcluir_SemNotas_DeveExibirConfirmacao()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto,
            "Trabalho");

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/categorias/{categoria.Id}/excluir");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Deseja realmente excluir");
        StringAssert.Contains(html, "Trabalho");
        StringAssert.Contains(html, "Esta ação não pode ser desfeita.");
        StringAssert.Contains(
            html,
            $"action=\"/categorias/{categoria.Id}/excluir\"");
        Assert.IsFalse(html.Contains("Não é possível excluir"));
    }

    [TestMethod]
    public async Task ObterExcluir_ComNotas_DeveExibirBloqueioSemConfirmacao()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto,
            "Trabalho");
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota ativa",
            PrioridadeNota.Alta,
            DadosTeste.AgoraUtc,
            categoria);

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/categorias/{categoria.Id}/excluir");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            html,
            "Não é possível excluir: existem 1 nota(s) vinculada(s).");
        StringAssert.Contains(html, "Cancelar");
        Assert.IsFalse(html.Contains("<form", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public async Task Excluir_ComCategoriaSemNotas_DeveRemoverERedirecionar()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto,
            "Trabalho");
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            $"/categorias/{categoria.Id}/excluir");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/categorias/{categoria.Id}/excluir",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual("/categorias", resposta.Headers.Location?.ToString());

        using var respostaLista = await _cliente.GetAsync("/categorias");
        StringAssert.Contains(
            await LerHtmlAsync(respostaLista),
            "Categoria excluída com sucesso.");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task Excluir_ComNotaAtiva_DeveRedirecionarParaConfirmacaoBloqueada()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto,
            "Trabalho");
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota ativa",
            PrioridadeNota.Alta,
            DadosTeste.AgoraUtc,
            categoria);

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/categorias/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/categorias/{categoria.Id}/excluir",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual(
            $"/categorias/{categoria.Id}/excluir",
            resposta.Headers.Location?.ToString());

        using var respostaConfirmacao = await _cliente.GetAsync(
            resposta.Headers.Location);
        StringAssert.Contains(
            await LerHtmlAsync(respostaConfirmacao),
            "Não é possível excluir: existem 1 nota(s) vinculada(s).");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(1, await contexto.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task Excluir_ComNotaNaLixeira_DeveRedirecionarParaConfirmacaoBloqueada()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto,
            "Trabalho");
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto,
            "Nota na lixeira",
            PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc,
            categoria);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/categorias/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/categorias/{categoria.Id}/excluir",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual(
            $"/categorias/{categoria.Id}/excluir",
            resposta.Headers.Location?.ToString());

        using var respostaConfirmacao = await _cliente.GetAsync(
            resposta.Headers.Location);
        StringAssert.Contains(
            await LerHtmlAsync(respostaConfirmacao),
            "Não é possível excluir: existem 1 nota(s) vinculada(s).");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(1, await contexto.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task Excluir_ComCategoriaInexistente_DeveRetornar404()
    {
        // Organizar
        var id = Guid.NewGuid();
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/categorias/nova");

        // Agir
        using var respostaConfirmacao = await _cliente.GetAsync(
            $"/categorias/{id}/excluir");
        using var respostaExclusao = await _cliente.PostAsync(
            $"/categorias/{id}/excluir",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(
            HttpStatusCode.NotFound,
            respostaConfirmacao.StatusCode);
        Assert.AreEqual(
            HttpStatusCode.NotFound,
            respostaExclusao.StatusCode);
    }

    [TestMethod]
    public async Task Criar_SemAntiforgery_DeveRetornar400ENaoSalvar()
    {
        // Agir
        using var resposta = await _cliente.PostAsync(
            "/categorias/nova",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Titulo"] = "Trabalho"
            }));

        // Verificar
        Assert.AreEqual(HttpStatusCode.BadRequest, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Categorias.CountAsync());
    }

    private static async Task<string> LerHtmlAsync(HttpResponseMessage resposta)
    {
        return WebUtility.HtmlDecode(await resposta.Content.ReadAsStringAsync());
    }

    private static FormUrlEncodedContent CriarFormularioComToken(string token)
    {
        return new FormUrlEncodedContent(new Dictionary<string, string>
        {
            [AntiforgeryTestesHelper.NomeCampo] = token
        });
    }

    private static FormUrlEncodedContent CriarFormulario(
        params (string Nome, string Valor)[] campos)
    {
        return new FormUrlEncodedContent(
            campos.ToDictionary(campo => campo.Nome, campo => campo.Valor));
    }

    private static FormUrlEncodedContent CriarFormulario(
        (string Nome, string Valor) campo,
        string token)
    {
        return CriarFormulario(
            campo,
            (AntiforgeryTestesHelper.NomeCampo, token));
    }
}
