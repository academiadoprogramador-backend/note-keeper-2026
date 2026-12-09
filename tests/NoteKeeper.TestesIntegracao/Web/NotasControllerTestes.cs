using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Aplicacao.Notas;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.TestesIntegracao.Infraestrutura;
using NoteKeeper.Web.Controllers;

namespace NoteKeeper.TestesIntegracao.Web;

/// <summary>
/// Testa as rotas, formulários, filtros e mensagens da área de notas.
/// </summary>
[TestClass]
public sealed class NotasControllerTestes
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
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Nenhuma nota cadastrada");
        StringAssert.Contains(html, "Criar nota");
        StringAssert.Contains(html, "menu-lateral__link active");
        StringAssert.Contains(html, "aria-current=\"page\"");
        StringAssert.Contains(html, ">Notas</span>");
        StringAssert.Contains(html, ">Categorias</span>");
        Assert.AreEqual(1, Regex.Matches(html, "menu-lateral__link active").Count);
    }

    [TestMethod]
    public async Task ObterIndex_ComNotas_DeveListarSomenteAtivasNaOrdemPadrao()
    {
        // Organizar
        var baixaAntiga = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Baixa antiga", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc.AddDays(-3));
        var altaAntiga = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Alta antiga", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc.AddDays(-2));
        var altaRecente = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Alta recente", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc);

        var naLixeira = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota na lixeira", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc.AddDays(-1));
        naLixeira.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        Assert.IsTrue(html.IndexOf(altaRecente.Titulo) < html.IndexOf(altaAntiga.Titulo));
        Assert.IsTrue(html.IndexOf(altaAntiga.Titulo) < html.IndexOf(baixaAntiga.Titulo));
        Assert.IsFalse(html.Contains(naLixeira.Titulo));
        StringAssert.Contains(html, "nota-prioridade-alta");
        StringAssert.Contains(html, "nota-prioridade-baixa");
    }

    [TestMethod]
    public async Task ObterIndex_ComFiltroCategoria_DeveFiltrarEPreservarSelecao()
    {
        // Organizar
        var trabalho = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var pessoal = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Pessoal");

        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota de trabalho", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota pessoal", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, pessoal);

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/notas?categoriaId={trabalho.Id}");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Nota de trabalho");
        Assert.IsFalse(html.Contains("Nota pessoal"));
        StringAssert.Matches(
            html,
            new Regex($"menu-lateral__categoria active[^>]*categoriaId={trabalho.Id}"));
        StringAssert.Contains(html, "aria-current=\"true\"");
    }

    [TestMethod]
    public async Task ObterIndex_ComFiltroPrioridade_DeveFiltrarEPreservarSelecao()
    {
        // Organizar
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota alta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota baixa", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);

        // Agir
        using var resposta = await _cliente.GetAsync("/notas?prioridade=Alta");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Nota alta");
        Assert.IsFalse(html.Contains("Nota baixa"));
        StringAssert.Matches(
            html,
            new Regex("menu-lateral__prioridade active[^>]*prioridade=Alta"));
    }

    [TestMethod]
    public async Task ObterIndex_ComFiltrosCombinados_DeveFiltrar()
    {
        // Organizar
        var trabalho = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var pessoal = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Pessoal");

        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Trabalho alta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Trabalho baixa", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Pessoal alta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, pessoal);

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/notas?categoriaId={trabalho.Id}&prioridade=Alta");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Trabalho alta");
        Assert.IsFalse(html.Contains("Trabalho baixa"));
        Assert.IsFalse(html.Contains("Pessoal alta"));
        StringAssert.Matches(
            html,
            new Regex($"menu-lateral__categoria active[^>]*categoriaId={trabalho.Id}"));
        StringAssert.Matches(
            html,
            new Regex("menu-lateral__prioridade active[^>]*prioridade=Alta"));
    }

    [TestMethod]
    public async Task ObterIndex_ComFiltrosInvalidos_DeveRetornar200ComMensagemEListarNotas()
    {
        // Organizar
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota ativa", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc);

        // Agir
        using var resposta = await _cliente.GetAsync(
            "/notas?categoriaId=abc&prioridade=Urgente");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, NotasController.MensagemFiltroInvalido);
        StringAssert.Contains(html, "Nota ativa");
    }

    [TestMethod]
    public async Task ObterIndex_ComCategoriaInexistente_DeveRetornar200ComMensagem()
    {
        // Organizar
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota ativa", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc);

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/notas?categoriaId={Guid.NewGuid()}");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, NotasController.MensagemFiltroInvalido);
        StringAssert.Contains(html, "Nota ativa");
    }

    [TestMethod]
    public async Task ObterIndex_SemResultadoParaFiltros_DeveExibirEstadoVazio()
    {
        // Organizar
        var trabalho = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var estudos = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Estudos");

        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota de trabalho", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, trabalho);

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/notas?categoriaId={estudos.Id}");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Nenhuma nota encontrada com os filtros");
        Assert.IsFalse(html.Contains("Nota de trabalho"));
        StringAssert.Matches(
            html,
            new Regex($"menu-lateral__categoria active[^>]*categoriaId={estudos.Id}"));
        StringAssert.Contains(html, "aria-current=\"true\"");
    }

    [TestMethod]
    public async Task ObterCriar_DeveExibirFormularioComPrioridadesECategorias()
    {
        // Organizar
        await DadosTeste.AdicionarCategoriaAsync(_banco.Contexto, "Trabalho");

        // Agir
        using var resposta = await _cliente.GetAsync("/notas/nova");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Nova nota");
        StringAssert.Contains(html, "name=\"Titulo\"");
        StringAssert.Contains(html, "name=\"Descricao\"");
        StringAssert.Contains(html, "name=\"Prioridade\"");
        StringAssert.Contains(html, "Baixa");
        StringAssert.Contains(html, "Média");
        StringAssert.Contains(html, "Alta");
        StringAssert.Contains(html, "name=\"CategoriasSelecionadas\"");
        StringAssert.Contains(html, "Trabalho");
    }

    [TestMethod]
    public async Task Criar_SemCategoria_DeveRedirecionarEExibirMensagem()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/notas/nova",
            CriarFormulario(
                ("Titulo", "Revisar proposta"),
                ("Descricao", "Conferir escopo."),
                ("Prioridade", "Alta"),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual("/notas", resposta.Headers.Location?.ToString());

        using var respostaLista = await _cliente.GetAsync("/notas");
        var htmlLista = await LerHtmlAsync(respostaLista);

        StringAssert.Contains(htmlLista, "Revisar proposta");
        StringAssert.Contains(htmlLista, "Nota criada com sucesso.");

        await using var contexto = _banco.CriarContexto();
        var nota = await contexto.Notas
            .Include(nota => nota.Categorias)
            .SingleAsync();

        Assert.AreEqual("Revisar proposta", nota.Titulo);
        Assert.AreEqual("Conferir escopo.", nota.Descricao);
        Assert.AreEqual(PrioridadeNota.Alta, nota.Prioridade);
        Assert.AreEqual(DateTimeKind.Utc, nota.CriadaEm.Kind);
        Assert.AreEqual(DateTimeKind.Utc, nota.AtualizadaEm.Kind);
        Assert.AreEqual(0, nota.Categorias.Count);
    }

    [TestMethod]
    public async Task Criar_ComVariasCategorias_DeveVincularTodas()
    {
        // Organizar
        var trabalho = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var estudos = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Estudos");
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/notas/nova",
            CriarFormulario(
                ("Titulo", "Revisar proposta"),
                ("Prioridade", "Alta"),
                ("CategoriasSelecionadas", trabalho.Id.ToString()),
                ("CategoriasSelecionadas", estudos.Id.ToString()),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        var nota = await contexto.Notas
            .Include(nota => nota.Categorias)
            .SingleAsync();

        Assert.AreEqual(2, nota.Categorias.Count);
        CollectionAssert.AreEquivalent(
            new[] { trabalho.Id, estudos.Id },
            nota.Categorias.Select(categoria => categoria.Id).ToArray());
    }

    [TestMethod]
    public async Task Criar_ComTituloVazio_DeveReexibirFormularioComErro()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/notas/nova",
            CriarFormulario(
                ("Titulo", string.Empty),
                ("Prioridade", "Alta"),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            await LerHtmlAsync(resposta),
            "Informe o título.");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Notas.CountAsync());
    }

    [TestMethod]
    public async Task Criar_ComTituloAcimaDoLimite_DeveReexibirFormularioComErro()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/notas/nova",
            CriarFormulario(
                ("Titulo", new string('a', 121)),
                ("Prioridade", "Alta"),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            await LerHtmlAsync(resposta),
            "O título deve ter no máximo 120 caracteres.");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Notas.CountAsync());
    }

    [TestMethod]
    public async Task Criar_ComPrioridadeInvalida_DeveReexibirFormularioComErro()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/notas/nova",
            CriarFormulario(
                ("Titulo", "Revisar proposta"),
                ("Prioridade", "Urgente"),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            await LerHtmlAsync(resposta),
            "Selecione uma prioridade válida.");

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Notas.CountAsync());
    }

    [TestMethod]
    public async Task Criar_ComCategoriaInexistente_DeveReexibirFormularioComErro()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/notas/nova",
            CriarFormulario(
                ("Titulo", "Revisar proposta"),
                ("Prioridade", "Alta"),
                ("CategoriasSelecionadas", Guid.NewGuid().ToString()),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            await LerHtmlAsync(resposta),
            NotaServico.MensagemCategoriaInvalida);

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Notas.CountAsync());
    }

    [TestMethod]
    public async Task Criar_SemAntiforgery_DeveRetornar400ENaoSalvar()
    {
        // Agir
        using var resposta = await _cliente.PostAsync(
            "/notas/nova",
            CriarFormulario(
                ("Titulo", "Revisar proposta"),
                ("Prioridade", "Alta")));

        // Verificar
        Assert.AreEqual(HttpStatusCode.BadRequest, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(0, await contexto.Notas.CountAsync());
    }

    [TestMethod]
    public async Task ObterDetalhes_ComNotaAtiva_DeveExibirDadosCompletos()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var nota = await AdicionarNotaComDescricaoAsync(
            "Revisar proposta",
            "Conferir escopo.",
            PrioridadeNota.Media,
            categoria);

        // Agir
        using var resposta = await _cliente.GetAsync($"/notas/{nota.Id}");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Revisar proposta");
        StringAssert.Contains(html, "Conferir escopo.");
        StringAssert.Contains(html, "Média");
        StringAssert.Contains(html, "Trabalho");
        StringAssert.Contains(html, "Criada em");
        StringAssert.Contains(html, "Atualizada em");
        StringAssert.Contains(html, "Editar");
    }

    [TestMethod]
    public async Task ObterDetalhes_ComNotaSemCategorias_DeveIndicarAusencia()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Revisar proposta", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);

        // Agir
        using var resposta = await _cliente.GetAsync($"/notas/{nota.Id}");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Sem categorias");
        StringAssert.Contains(html, "Sem descrição");
    }

    [TestMethod]
    public async Task ObterDetalhes_ComNotaInexistenteOuNaLixeira_DeveRetornar404()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var respostaInexistente = await _cliente.GetAsync(
            $"/notas/{Guid.NewGuid()}");
        using var respostaLixeira = await _cliente.GetAsync($"/notas/{nota.Id}");

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, respostaInexistente.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, respostaLixeira.StatusCode);
    }

    [TestMethod]
    public async Task ObterEditar_ComNotaAtiva_DevePreencherFormulario()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var nota = await AdicionarNotaComDescricaoAsync(
            "Titulo atual",
            "Descricao atual",
            PrioridadeNota.Alta,
            categoria);

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/notas/{nota.Id}/editar");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "value=\"Titulo atual\"");
        StringAssert.Contains(html, "Descricao atual");
        StringAssert.Matches(html, new Regex("value=\"Alta\"[^>]*selected"));
        StringAssert.Matches(
            html,
            new Regex($"value=\"{categoria.Id}\"[^>]*checked"));
    }

    [TestMethod]
    public async Task Editar_ComDadosValidos_DeveAtualizarERedirecionar()
    {
        // Organizar
        var criadaEm = DadosTeste.AgoraUtc.AddDays(-1);
        var categoriaAntiga = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var categoriaNova = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Estudos");
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Titulo antigo", PrioridadeNota.Baixa,
            criadaEm, categoriaAntiga);

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            $"/notas/{nota.Id}/editar");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/notas/{nota.Id}/editar",
            CriarFormulario(
                ("Titulo", "Titulo novo"),
                ("Descricao", "Descricao nova"),
                ("Prioridade", "Alta"),
                ("CategoriasSelecionadas", categoriaNova.Id.ToString()),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual(
            $"/notas/{nota.Id}",
            resposta.Headers.Location?.ToString());

        using var respostaDetalhe = await _cliente.GetAsync(
            resposta.Headers.Location);
        var htmlDetalhe = await LerHtmlAsync(respostaDetalhe);

        StringAssert.Contains(htmlDetalhe, "Nota atualizada com sucesso.");
        StringAssert.Contains(htmlDetalhe, "Titulo novo");
        StringAssert.Contains(htmlDetalhe, "Descricao nova");
        StringAssert.Contains(htmlDetalhe, "Estudos");

        await using var contexto = _banco.CriarContexto();
        var atualizada = await contexto.Notas
            .AsNoTracking()
            .Include(nota => nota.Categorias)
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.AreEqual("Titulo novo", atualizada.Titulo);
        Assert.AreEqual("Descricao nova", atualizada.Descricao);
        Assert.AreEqual(PrioridadeNota.Alta, atualizada.Prioridade);
        Assert.AreEqual(criadaEm, atualizada.CriadaEm);
        Assert.IsTrue(atualizada.AtualizadaEm > criadaEm);
        Assert.AreEqual(1, atualizada.Categorias.Count);
        Assert.AreEqual(categoriaNova.Id, atualizada.Categorias.Single().Id);
    }

    [TestMethod]
    public async Task Editar_ComCategoriaInexistente_DeveReexibirErroENaoAlterar()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Titulo antigo", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc.AddDays(-1));
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            $"/notas/{nota.Id}/editar");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/notas/{nota.Id}/editar",
            CriarFormulario(
                ("Titulo", "Titulo novo"),
                ("Prioridade", "Alta"),
                ("CategoriasSelecionadas", Guid.NewGuid().ToString()),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(
            await LerHtmlAsync(resposta),
            NotaServico.MensagemCategoriaInvalida);

        await using var contexto = _banco.CriarContexto();
        var inalterada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.AreEqual("Titulo antigo", inalterada.Titulo);
        Assert.AreEqual(PrioridadeNota.Baixa, inalterada.Prioridade);
    }

    [TestMethod]
    public async Task Editar_ComNotaInexistenteOuNaLixeira_DeveRetornar404()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var respostaInexistenteGet = await _cliente.GetAsync(
            $"/notas/{Guid.NewGuid()}/editar");
        using var respostaLixeiraGet = await _cliente.GetAsync(
            $"/notas/{nota.Id}/editar");
        using var respostaLixeiraPost = await _cliente.PostAsync(
            $"/notas/{nota.Id}/editar",
            CriarFormulario(
                ("Titulo", "Titulo novo"),
                ("Prioridade", "Alta"),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(
            HttpStatusCode.NotFound,
            respostaInexistenteGet.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, respostaLixeiraGet.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, respostaLixeiraPost.StatusCode);

        await using var contexto = _banco.CriarContexto();
        var inalterada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.AreEqual("Nota na lixeira", inalterada.Titulo);
        Assert.IsNotNull(inalterada.ExcluidaEm);
    }

    [TestMethod]
    public async Task Editar_SemAntiforgery_DeveRetornar400ENaoAlterar()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Titulo antigo", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/notas/{nota.Id}/editar",
            CriarFormulario(
                ("Titulo", "Titulo novo"),
                ("Prioridade", "Alta")));

        // Verificar
        Assert.AreEqual(HttpStatusCode.BadRequest, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        Assert.AreEqual(
            "Titulo antigo",
            (await contexto.Notas.AsNoTracking().SingleAsync()).Titulo);
    }

    [TestMethod]
    public async Task ObterIndex_ComNotaAtiva_DeveExibirLinkParaConfirmacao()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Revisar proposta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc);

        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        StringAssert.Contains(html, $"href=\"/notas/{nota.Id}/excluir\"");
        StringAssert.Contains(html, "title=\"Excluir\"");
        StringAssert.Contains(html, "aria-label=\"Excluir\"");
        Assert.IsFalse(html.Contains("<span>Excluir</span>"));
        Assert.IsFalse(html.Contains("confirm("));
    }

    [TestMethod]
    public async Task ObterDetalhes_ComNotaAtiva_DeveExibirLinkParaConfirmacao()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Revisar proposta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc);

        // Agir
        using var resposta = await _cliente.GetAsync($"/notas/{nota.Id}");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        StringAssert.Contains(html, $"href=\"/notas/{nota.Id}/excluir\"");
        StringAssert.Matches(html, new Regex(">\\s*Excluir\\s*<"));
        Assert.IsFalse(html.Contains("confirm("));
    }

    [TestMethod]
    public async Task ObterExcluir_ComNotaAtiva_DeveExibirViewDeConfirmacao()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Revisar proposta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, categoria);

        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/notas/{nota.Id}/excluir");
        var html = await LerHtmlAsync(resposta);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "Mover nota para a lixeira");
        StringAssert.Contains(html, "Revisar proposta");
        StringAssert.Contains(html, "Trabalho");
        StringAssert.Contains(html, $"action=\"/notas/{nota.Id}/excluir\"");
        StringAssert.Contains(html, "method=\"post\"");
        StringAssert.Contains(html, AntiforgeryTestesHelper.NomeCampo);
        StringAssert.Contains(html, "Cancelar");
        Assert.IsFalse(html.Contains("confirm("));
    }

    [TestMethod]
    public async Task ObterExcluir_ComNotaInexistenteOuNaLixeira_DeveRetornar404()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        // Agir
        using var respostaInexistente = await _cliente.GetAsync(
            $"/notas/{Guid.NewGuid()}/excluir");
        using var respostaLixeira = await _cliente.GetAsync(
            $"/notas/{nota.Id}/excluir");

        // Verificar
        Assert.AreEqual(
            HttpStatusCode.NotFound,
            respostaInexistente.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, respostaLixeira.StatusCode);
    }

    [TestMethod]
    public async Task Excluir_ComNotaAtiva_DeveMoverParaLixeiraERedirecionar()
    {
        // Organizar
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Revisar proposta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc.AddDays(-1), categoria);

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            $"/notas/{nota.Id}/excluir");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/notas/{nota.Id}/excluir",
            CriarFormulario(
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);
        Assert.AreEqual("/notas", resposta.Headers.Location?.ToString());

        using var respostaNotas = await _cliente.GetAsync("/notas");
        var htmlNotas = await LerHtmlAsync(respostaNotas);

        StringAssert.Contains(htmlNotas, "Nota movida para a lixeira.");
        Assert.IsFalse(htmlNotas.Contains("Revisar proposta"));

        using var respostaLixeira = await _cliente.GetAsync("/lixeira");
        StringAssert.Contains(
            await LerHtmlAsync(respostaLixeira),
            "Revisar proposta");

        await using var contexto = _banco.CriarContexto();
        var movida = await contexto.Notas
            .AsNoTracking()
            .Include(registro => registro.Categorias)
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.IsNotNull(movida.ExcluidaEm);
        Assert.AreEqual(1, movida.Categorias.Count);
        Assert.AreEqual(categoria.Id, movida.Categorias.Single().Id);
    }

    [TestMethod]
    public async Task Excluir_ComNotaInexistenteOuNaLixeira_DeveRetornar404()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await _banco.Contexto.SaveChangesAsync();

        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var respostaInexistente = await _cliente.PostAsync(
            $"/notas/{Guid.NewGuid()}/excluir",
            CriarFormulario(
                (AntiforgeryTestesHelper.NomeCampo, token)));
        using var respostaLixeira = await _cliente.PostAsync(
            $"/notas/{nota.Id}/excluir",
            CriarFormulario(
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(
            HttpStatusCode.NotFound,
            respostaInexistente.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, respostaLixeira.StatusCode);

        await using var contexto = _banco.CriarContexto();
        var inalterada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.IsNotNull(inalterada.ExcluidaEm);
    }

    [TestMethod]
    public async Task Excluir_SemAntiforgery_DeveRetornar400ENaoAlterar()
    {
        // Organizar
        var nota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Revisar proposta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc);

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/notas/{nota.Id}/excluir",
            new FormUrlEncodedContent([]));

        // Verificar
        Assert.AreEqual(HttpStatusCode.BadRequest, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        var inalterada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(registro => registro.Id == nota.Id);

        Assert.IsNull(inalterada.ExcluidaEm);
    }

    private async Task<Nota> AdicionarNotaComDescricaoAsync(
        string titulo,
        string descricao,
        PrioridadeNota prioridade,
        params Categoria[] categorias)
    {
        var nota = Nota.Criar(
            titulo,
            descricao,
            prioridade,
            DadosTeste.AgoraUtc);

        foreach (var categoria in categorias)
        {
            nota.AdicionarCategoria(categoria);
        }

        _banco.Contexto.Notas.Add(nota);
        await _banco.Contexto.SaveChangesAsync();

        return nota;
    }

    private static async Task<string> LerHtmlAsync(HttpResponseMessage resposta)
    {
        return WebUtility.HtmlDecode(await resposta.Content.ReadAsStringAsync());
    }

    private static FormUrlEncodedContent CriarFormulario(
        params (string Nome, string Valor)[] campos)
    {
        return new FormUrlEncodedContent(campos.Select(campo =>
            new KeyValuePair<string, string>(campo.Nome, campo.Valor)));
    }
}
