using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.TestesIntegracao.Infraestrutura;

namespace NoteKeeper.TestesIntegracao.Web;

/// <summary>
/// Testa a listagem, a restauração e a exclusão definitiva de notas na lixeira.
/// </summary>
[TestClass]
public sealed class LixeiraControllerTestes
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
    public async Task ObterIndex_SemNotas_DeveExibirEstadoVazioENavegacaoAtiva()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/lixeira");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Nenhuma nota na lixeira");
        StringAssert.Contains(html, "menu-lateral__link active");
        StringAssert.Contains(html, "aria-current=\"page\"");
        StringAssert.Contains(html, ">Lixeira</span>");
        StringAssert.Contains(html, ">Notas</span>");
        StringAssert.Contains(html, ">Categorias</span>");
        Assert.AreEqual(1, Regex.Matches(html, "menu-lateral__link active").Count);
    }

    [TestMethod]
    public async Task ObterIndex_ComNotas_DeveListarSomenteExcluidasComDataEOrdem()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");

        var ativa = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota ativa", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);

        var excluidaAntes = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Excluida antes", PrioridadeNota.Media,
            DadosTeste.AgoraUtc.AddDays(-3), categoria);
        excluidaAntes.MoverParaLixeira(DadosTeste.AgoraUtc.AddDays(-2));

        var excluidaDepois = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Excluida depois", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc.AddDays(-4), categoria);
        excluidaDepois.MoverParaLixeira(DadosTeste.AgoraUtc);

        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var resposta = await _cliente.GetAsync("/lixeira");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        Assert.IsFalse(html.Contains(ativa.Titulo));
        Assert.IsTrue(
            html.IndexOf(excluidaDepois.Titulo) < html.IndexOf(excluidaAntes.Titulo));
        StringAssert.Contains(html, "Excluída em");
        StringAssert.Contains(
            html,
            DadosTeste.AgoraUtc.ToString("dd/MM/yyyy HH:mm"));
        StringAssert.Contains(html, "Trabalho");
        StringAssert.Contains(html, "Restaurar");
        StringAssert.Contains(html, "Excluir definitivamente");
        StringAssert.Contains(
            html,
            $"href=\"/lixeira/{excluidaDepois.Id}/excluir-definitivamente\"");
        StringAssert.Contains(
            html,
            $"href=\"/lixeira/{excluidaAntes.Id}/excluir-definitivamente\"");
        StringAssert.Contains(
            html,
            $"action=\"/lixeira/{excluidaDepois.Id}/restaurar\"");
        Assert.IsFalse(html.Contains("confirm("));
    }

    [TestMethod]
    public async Task ObterIndex_DeveExibirLinkParaViewDeConfirmacao()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var resposta = await _cliente.GetAsync("/lixeira");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        var formularioRestaurar = Regex.Match(
            html,
            $@"<form[^>]*action=""/lixeira/{nota.Id}/restaurar""[\s\S]*?</form>");

        Assert.IsTrue(formularioRestaurar.Success);
        StringAssert.Contains(
            html,
            $"href=\"/lixeira/{nota.Id}/excluir-definitivamente\"");
        Assert.IsFalse(html.Contains("confirm("));
    }

    [TestMethod]
    public async Task ObterExcluirDefinitivamente_ComNotaNaLixeira_DeveExibirViewDeConfirmacao()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc, categoria);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/lixeira/{nota.Id}/excluir-definitivamente");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Excluir nota definitivamente");
        StringAssert.Contains(html, "Nota na lixeira");
        StringAssert.Contains(html, "Trabalho");
        StringAssert.Contains(html, "Esta ação não pode ser desfeita");
        StringAssert.Contains(html, "Excluída em");
        StringAssert.Contains(
            html,
            $"action=\"/lixeira/{nota.Id}/excluir-definitivamente\"");
        StringAssert.Contains(html, "method=\"post\"");
        StringAssert.Contains(html, AntiforgeryTestesHelper.NomeCampo);
        StringAssert.Contains(html, "Cancelar");
        Assert.IsFalse(html.Contains("confirm("));
    }

    [TestMethod]
    public async Task ObterExcluirDefinitivamente_ComNotaAtivaOuInexistente_DeveRetornar404()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota ativa", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);

        // Agir
        using var respostaAtiva = await _cliente.GetAsync(
            $"/lixeira/{nota.Id}/excluir-definitivamente");
        using var respostaInexistente = await _cliente.GetAsync(
            $"/lixeira/{Guid.NewGuid()}/excluir-definitivamente");

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, respostaAtiva.StatusCode);
        Assert.AreEqual(
            HttpStatusCode.NotFound,
            respostaInexistente.StatusCode);
    }

    [TestMethod]
    public async Task Restaurar_ComNotaNaLixeira_DeveVoltarParaNotasEPreservarCategorias()
    {
        // Organizar
        var criadaEm = DadosTeste.AgoraUtc.AddDays(-3);
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Revisar proposta", PrioridadeNota.Alta,
            criadaEm, categoria);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc.AddDays(-1));
        await _banco.Contexto.SaveChangesAsync();

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/lixeira");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/lixeira/{nota.Id}/restaurar",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual("/lixeira", resposta.Headers.Location?.ToString());

        using var respostaLixeira = await _cliente.GetAsync(
            resposta.Headers.Location);
        StringAssert.Contains(
            await LerHtmlAsync(respostaLixeira),
            "Nota restaurada com sucesso.");

        using var respostaNotas = await _cliente.GetAsync("/notas");
        StringAssert.Contains(
            await LerHtmlAsync(respostaNotas),
            "Revisar proposta");

        await using var contexto = _banco.CriarContexto();
        var restaurada = await contexto.Notas
            .AsNoTracking()
            .Include(registro => registro.Categorias)
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.IsNull(restaurada.ExcluidaEm);
        Assert.AreEqual(criadaEm, restaurada.CriadaEm);
        Assert.IsTrue(restaurada.AtualizadaEm > criadaEm);
        Assert.AreEqual(1, restaurada.Categorias.Count);
        Assert.AreEqual(categoria.Id, restaurada.Categorias.Single().Id);
    }

    [TestMethod]
    public async Task Restaurar_ComNotaAtiva_DeveRedirecionarComErroENaoAlterar()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota ativa", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/lixeira/{nota.Id}/restaurar",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual("/lixeira", resposta.Headers.Location?.ToString());

        using var respostaLixeira = await _cliente.GetAsync(
            resposta.Headers.Location);
        StringAssert.Contains(
            await LerHtmlAsync(respostaLixeira),
            "A nota não está na lixeira.");

        await using var contexto = _banco.CriarContexto();
        var inalterada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.IsNull(inalterada.ExcluidaEm);
    }

    [TestMethod]
    public async Task Restaurar_ComNotaInexistente_DeveRetornar404()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/lixeira/{Guid.NewGuid()}/restaurar",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [TestMethod]
    public async Task ExcluirDefinitivamente_ComNotaNaLixeira_DeveRemoverNotaEVinculos()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota a excluir", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc, categoria);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/lixeira");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/lixeira/{nota.Id}/excluir-definitivamente",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual("/lixeira", resposta.Headers.Location?.ToString());

        using var respostaLixeira = await _cliente.GetAsync(
            resposta.Headers.Location);
        StringAssert.Contains(
            await LerHtmlAsync(respostaLixeira),
            "Nota excluída definitivamente.");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Notas.CountAsync());
        Assert.AreEqual(0, await contexto.NotaCategorias.CountAsync());
        Assert.AreEqual(1, await contexto.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task ExcluirDefinitivamente_ComNotaAtiva_DeveRecusarEManterNota()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota ativa", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/lixeira/{nota.Id}/excluir-definitivamente",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual("/notas", resposta.Headers.Location?.ToString());

        using var respostaNotas = await _cliente.GetAsync("/notas");
        StringAssert.Contains(
            await LerHtmlAsync(respostaNotas),
            "Apenas notas na lixeira podem ser excluídas definitivamente.");

        await using var contexto = _banco.CriarContexto();
        var inalterada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.IsNull(inalterada.ExcluidaEm);
    }

    [TestMethod]
    public async Task ExcluirDefinitivamente_ComNotaInexistente_DeveRetornar404()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/lixeira/{Guid.NewGuid()}/excluir-definitivamente",
            CriarFormularioComToken(token));

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [TestMethod]
    public async Task Restaurar_SemAntiforgery_DeveRetornar400ENaoAlterar()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/lixeira/{nota.Id}/restaurar",
            new FormUrlEncodedContent([]));

        // Verificar
        Assert.AreEqual(HttpStatusCode.BadRequest, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        var inalterada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.IsNotNull(inalterada.ExcluidaEm);
    }

    [TestMethod]
    public async Task ExcluirDefinitivamente_SemAntiforgery_DeveRetornar400ENaoRemover()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/lixeira/{nota.Id}/excluir-definitivamente",
            new FormUrlEncodedContent([]));

        // Verificar
        Assert.AreEqual(HttpStatusCode.BadRequest, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(1, await contexto.Notas.CountAsync());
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
}
