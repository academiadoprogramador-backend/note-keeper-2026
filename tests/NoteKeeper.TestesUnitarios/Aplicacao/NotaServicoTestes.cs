using NoteKeeper.Aplicacao.Notas;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Dominio.Excecoes;
using NoteKeeper.TestesUnitarios.Aplicacao.Fakes;

namespace NoteKeeper.TestesUnitarios.Aplicacao;

/// <summary>
/// Testa os casos de uso de gerenciamento de notas ativas.
/// </summary>
[TestClass]
public sealed class NotaServicoTestes
{
    private static readonly DateTime AgoraUtc =
        new(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);

    private readonly NotaRepositorioFake _notaRepositorio = new();
    private readonly CategoriaRepositorioFake _categoriaRepositorio = new();
    private readonly UnidadeDeTrabalhoFake _unidadeDeTrabalho = new();
    private readonly RelogioFixo _relogio = new(AgoraUtc);
    private NotaServico _servico = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _servico = new NotaServico(
            _notaRepositorio,
            _categoriaRepositorio,
            _unidadeDeTrabalho,
            _relogio);
    }

    [TestMethod]
    public async Task CriarAsync_ComTituloComEspacos_DeveNormalizarESalvar()
    {
        // Agir
        var resultado = await _servico.CriarAsync(
            "  Revisar   proposta  ",
            "  Conferir escopo.  ",
            PrioridadeNota.Alta,
            []);

        // Verificar
        Assert.AreEqual("Revisar   proposta", resultado.Titulo);
        Assert.AreEqual("Conferir escopo.", resultado.Descricao);
        Assert.AreEqual(PrioridadeNota.Alta, resultado.Prioridade);
        Assert.AreEqual(AgoraUtc, resultado.CriadaEm);
        Assert.AreEqual(AgoraUtc, resultado.AtualizadaEm);
        Assert.AreEqual(0, resultado.Categorias.Count);
        Assert.AreEqual(1, _notaRepositorio.Adicionadas.Count);
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task CriarAsync_SemCategorias_DeveCriarSemConsultarCategorias()
    {
        // Agir
        var resultado = await _servico.CriarAsync(
            "Revisar proposta",
            null,
            PrioridadeNota.Media,
            []);

        // Verificar
        Assert.AreEqual(0, resultado.Categorias.Count);
        Assert.AreEqual(1, _notaRepositorio.Adicionadas.Count);
        Assert.AreEqual(0, _categoriaRepositorio.IdsConsultados.Count);
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task CriarAsync_ComVariasCategorias_DeveVincularTodas()
    {
        // Organizar
        var trabalho = AdicionarCategoriaExistente("Trabalho");
        var estudos = AdicionarCategoriaExistente("Estudos");

        // Agir
        var resultado = await _servico.CriarAsync(
            "Revisar proposta",
            null,
            PrioridadeNota.Alta,
            [trabalho.Id, estudos.Id]);

        // Verificar
        Assert.AreEqual(2, resultado.Categorias.Count);
        CollectionAssert.AreEqual(
            new[] { "Estudos", "Trabalho" },
            resultado.Categorias.Select(categoria => categoria.Titulo).ToArray());
        Assert.AreEqual(1, _notaRepositorio.Adicionadas.Count);
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task CriarAsync_ComTituloVazio_DeveLancarExcecaoDeValidacao()
    {
        // Agir
        await Assert.ThrowsExactlyAsync<ExcecaoValidacaoDominio>(
            () => _servico.CriarAsync(
                "   ",
                null,
                PrioridadeNota.Alta,
                []));

        // Verificar
        Assert.AreEqual(0, _notaRepositorio.Adicionadas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task CriarAsync_ComTituloAcimaDoLimite_DeveLancarExcecaoDeValidacao()
    {
        // Organizar
        var titulo = new string('a', Nota.TamanhoMaximoTitulo + 1);

        // Agir
        await Assert.ThrowsExactlyAsync<ExcecaoValidacaoDominio>(
            () => _servico.CriarAsync(
                titulo,
                null,
                PrioridadeNota.Alta,
                []));

        // Verificar
        Assert.AreEqual(0, _notaRepositorio.Adicionadas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task CriarAsync_ComPrioridadeInvalida_DeveLancarExcecaoDeValidacao()
    {
        // Agir
        await Assert.ThrowsExactlyAsync<ExcecaoValidacaoDominio>(
            () => _servico.CriarAsync(
                "Revisar proposta",
                null,
                (PrioridadeNota)99,
                []));

        // Verificar
        Assert.AreEqual(0, _notaRepositorio.Adicionadas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task CriarAsync_ComCategoriaInexistente_DeveLancarExcecaoDeValidacao()
    {
        // Agir
        var excecao = await Assert.ThrowsExactlyAsync<ExcecaoValidacaoDominio>(
            () => _servico.CriarAsync(
                "Revisar proposta",
                null,
                PrioridadeNota.Alta,
                [Guid.NewGuid()]));

        // Verificar
        Assert.AreEqual(NotaServico.MensagemCategoriaInvalida, excecao.Message);
        Assert.AreEqual(0, _notaRepositorio.Adicionadas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task CriarAsync_ComCategoriaRepetida_DeveLancarExcecaoDeValidacao()
    {
        // Organizar
        var trabalho = AdicionarCategoriaExistente("Trabalho");

        // Agir
        var excecao = await Assert.ThrowsExactlyAsync<ExcecaoValidacaoDominio>(
            () => _servico.CriarAsync(
                "Revisar proposta",
                null,
                PrioridadeNota.Alta,
                [trabalho.Id, trabalho.Id]));

        // Verificar
        Assert.AreEqual(NotaServico.MensagemCategoriaRepetida, excecao.Message);
        Assert.AreEqual(0, _notaRepositorio.Adicionadas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
        Assert.AreEqual(0, _categoriaRepositorio.IdsConsultados.Count);
    }

    [TestMethod]
    public async Task ListarAsync_ComFiltros_DeveRetornarSomenteNotasCorrespondentes()
    {
        // Organizar
        var trabalho = AdicionarCategoriaExistente("Trabalho");
        var pessoal = AdicionarCategoriaExistente("Pessoal");

        AdicionarNotaExistente(
            "Trabalho alta",
            PrioridadeNota.Alta,
            AgoraUtc,
            trabalho);
        AdicionarNotaExistente(
            "Trabalho baixa",
            PrioridadeNota.Baixa,
            AgoraUtc,
            trabalho);
        AdicionarNotaExistente(
            "Pessoal alta",
            PrioridadeNota.Alta,
            AgoraUtc,
            pessoal);

        // Agir
        var notas = await _servico.ListarAsync(
            trabalho.Id,
            PrioridadeNota.Alta);

        // Verificar
        Assert.AreEqual(1, notas.Count);
        Assert.AreEqual("Trabalho alta", notas[0].Titulo);
    }

    [TestMethod]
    public async Task ListarAsync_SemFiltros_DeveOrdenarPorPrioridadeECriadaEm()
    {
        // Organizar
        var baixaAntiga = AdicionarNotaExistente(
            "Baixa antiga",
            PrioridadeNota.Baixa,
            AgoraUtc.AddDays(-3));
        var altaAntiga = AdicionarNotaExistente(
            "Alta antiga",
            PrioridadeNota.Alta,
            AgoraUtc.AddDays(-2));
        var altaRecente = AdicionarNotaExistente(
            "Alta recente",
            PrioridadeNota.Alta,
            AgoraUtc);

        // Agir
        var notas = await _servico.ListarAsync();

        // Verificar
        CollectionAssert.AreEqual(
            new[] { altaRecente.Id, altaAntiga.Id, baixaAntiga.Id },
            notas.Select(nota => nota.Id).ToArray());
    }

    [TestMethod]
    public async Task ObterAsync_ComNotaAtiva_DeveRetornarDadosCompletos()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            AgoraUtc.AddDays(-1),
            categoria);

        // Agir
        var resultado = await _servico.ObterAsync(nota.Id);

        // Verificar
        Assert.IsNotNull(resultado);
        Assert.AreEqual(nota.Id, resultado.Id);
        Assert.AreEqual("Revisar proposta", resultado.Titulo);
        Assert.AreEqual(PrioridadeNota.Alta, resultado.Prioridade);
        Assert.AreEqual(1, resultado.Categorias.Count);
        Assert.AreEqual("Trabalho", resultado.Categorias[0].Titulo);
    }

    [TestMethod]
    public async Task ObterAsync_ComNotaNaLixeira_DeveRetornarNulo()
    {
        // Organizar
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            AgoraUtc);
        nota.MoverParaLixeira(AgoraUtc);

        // Agir
        var resultado = await _servico.ObterAsync(nota.Id);

        // Verificar
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObterAsync_ComNotaInexistente_DeveRetornarNulo()
    {
        // Agir
        var resultado = await _servico.ObterAsync(Guid.NewGuid());

        // Verificar
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task EditarAsync_ComNotaAtiva_DeveAtualizarDadosEData()
    {
        // Organizar
        var categoriaAntiga = AdicionarCategoriaExistente("Trabalho");
        var categoriaNova = AdicionarCategoriaExistente("Estudos");
        var criadaEm = AgoraUtc.AddDays(-1);
        var nota = AdicionarNotaExistente(
            "Titulo antigo",
            PrioridadeNota.Baixa,
            criadaEm,
            categoriaAntiga);

        // Agir
        var resultado = await _servico.EditarAsync(
            nota.Id,
            "Titulo novo",
            "Descricao nova",
            PrioridadeNota.Alta,
            [categoriaNova.Id]);

        // Verificar
        Assert.IsNotNull(resultado);
        Assert.AreEqual("Titulo novo", resultado.Titulo);
        Assert.AreEqual("Descricao nova", resultado.Descricao);
        Assert.AreEqual(PrioridadeNota.Alta, resultado.Prioridade);
        Assert.AreEqual(criadaEm, resultado.CriadaEm);
        Assert.AreEqual(AgoraUtc, resultado.AtualizadaEm);
        Assert.AreEqual(1, resultado.Categorias.Count);
        Assert.AreEqual("Estudos", resultado.Categorias[0].Titulo);
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task EditarAsync_ComCategoriaInexistente_DeveLancarENaoSalvar()
    {
        // Organizar
        var nota = AdicionarNotaExistente(
            "Titulo antigo",
            PrioridadeNota.Baixa,
            AgoraUtc.AddDays(-1));

        // Agir
        var excecao = await Assert.ThrowsExactlyAsync<ExcecaoValidacaoDominio>(
            () => _servico.EditarAsync(
                nota.Id,
                "Titulo novo",
                null,
                PrioridadeNota.Alta,
                [Guid.NewGuid()]));

        // Verificar
        Assert.AreEqual(NotaServico.MensagemCategoriaInvalida, excecao.Message);
        Assert.AreEqual("Titulo antigo", nota.Titulo);
        Assert.AreEqual(PrioridadeNota.Baixa, nota.Prioridade);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task EditarAsync_ComCategoriaRepetida_DeveLancarENaoSalvar()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");
        var nota = AdicionarNotaExistente(
            "Titulo antigo",
            PrioridadeNota.Baixa,
            AgoraUtc.AddDays(-1));

        // Agir
        var excecao = await Assert.ThrowsExactlyAsync<ExcecaoValidacaoDominio>(
            () => _servico.EditarAsync(
                nota.Id,
                "Titulo novo",
                null,
                PrioridadeNota.Alta,
                [categoria.Id, categoria.Id]));

        // Verificar
        Assert.AreEqual(NotaServico.MensagemCategoriaRepetida, excecao.Message);
        Assert.AreEqual("Titulo antigo", nota.Titulo);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task EditarAsync_ComNotaNaLixeira_DeveRetornarNulo()
    {
        // Organizar
        var nota = AdicionarNotaExistente(
            "Titulo antigo",
            PrioridadeNota.Baixa,
            AgoraUtc);
        nota.MoverParaLixeira(AgoraUtc);

        // Agir
        var resultado = await _servico.EditarAsync(
            nota.Id,
            "Titulo novo",
            null,
            PrioridadeNota.Alta,
            []);

        // Verificar
        Assert.IsNull(resultado);
        Assert.AreEqual("Titulo antigo", nota.Titulo);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task EditarAsync_ComNotaInexistente_DeveRetornarNulo()
    {
        // Agir
        var resultado = await _servico.EditarAsync(
            Guid.NewGuid(),
            "Titulo novo",
            null,
            PrioridadeNota.Alta,
            []);

        // Verificar
        Assert.IsNull(resultado);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task MoverParaLixeiraAsync_ComNotaAtiva_DevePreencherExcluidaEmEPreservarCategorias()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            AgoraUtc.AddDays(-1),
            categoria);

        // Agir
        var resultado = await _servico.MoverParaLixeiraAsync(nota.Id);

        // Verificar
        Assert.AreEqual(StatusOperacaoNota.Sucesso, resultado.Status);
        Assert.AreEqual(AgoraUtc, nota.ExcluidaEm);
        Assert.AreEqual(AgoraUtc, nota.AtualizadaEm);
        Assert.IsTrue(nota.EstaNaLixeira);
        Assert.AreEqual(1, nota.Categorias.Count);
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task MoverParaLixeiraAsync_ComNotaInexistente_DeveRetornarNaoEncontrada()
    {
        // Agir
        var resultado = await _servico.MoverParaLixeiraAsync(Guid.NewGuid());

        // Verificar
        Assert.AreEqual(StatusOperacaoNota.NaoEncontrada, resultado.Status);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task MoverParaLixeiraAsync_ComNotaNaLixeira_DeveRetornarNaoEncontrada()
    {
        // Organizar
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            AgoraUtc.AddDays(-1));
        nota.MoverParaLixeira(AgoraUtc.AddHours(-1));

        // Agir
        var resultado = await _servico.MoverParaLixeiraAsync(nota.Id);

        // Verificar
        Assert.AreEqual(StatusOperacaoNota.NaoEncontrada, resultado.Status);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task ListarNaLixeiraAsync_DeveRetornarSomenteExcluidasNaOrdemDeExclusao()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");
        AdicionarNotaExistente(
            "Nota ativa",
            PrioridadeNota.Alta,
            AgoraUtc.AddDays(-3));

        var excluidaAntes = AdicionarNotaExistente(
            "Excluida antes",
            PrioridadeNota.Media,
            AgoraUtc.AddDays(-4),
            categoria);
        excluidaAntes.MoverParaLixeira(AgoraUtc.AddDays(-2));

        var excluidaDepois = AdicionarNotaExistente(
            "Excluida depois",
            PrioridadeNota.Baixa,
            AgoraUtc.AddDays(-5),
            categoria);
        excluidaDepois.MoverParaLixeira(AgoraUtc.AddDays(-1));

        // Agir
        var notas = await _servico.ListarNaLixeiraAsync();

        // Verificar
        CollectionAssert.AreEqual(
            new[] { excluidaDepois.Id, excluidaAntes.Id },
            notas.Select(nota => nota.Id).ToArray());
        Assert.AreEqual(AgoraUtc.AddDays(-1), notas[0].ExcluidaEm);
        Assert.AreEqual(1, notas[0].Categorias.Count);
        Assert.AreEqual("Trabalho", notas[0].Categorias[0].Titulo);
    }

    [TestMethod]
    public async Task ListarNaLixeiraAsync_SemNotas_DeveRetornarVazio()
    {
        // Organizar
        AdicionarNotaExistente(
            "Nota ativa",
            PrioridadeNota.Alta,
            AgoraUtc);

        // Agir
        var notas = await _servico.ListarNaLixeiraAsync();

        // Verificar
        Assert.AreEqual(0, notas.Count);
    }

    [TestMethod]
    public async Task ObterNaLixeiraAsync_ComNotaNaLixeira_DeveRetornarDadosCompletos()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            AgoraUtc.AddDays(-2),
            categoria);
        nota.MoverParaLixeira(AgoraUtc.AddDays(-1));

        // Agir
        var resultado = await _servico.ObterNaLixeiraAsync(nota.Id);

        // Verificar
        Assert.IsNotNull(resultado);
        Assert.AreEqual(nota.Id, resultado.Id);
        Assert.AreEqual("Revisar proposta", resultado.Titulo);
        Assert.AreEqual(PrioridadeNota.Alta, resultado.Prioridade);
        Assert.AreEqual(AgoraUtc.AddDays(-1), resultado.ExcluidaEm);
        Assert.AreEqual(1, resultado.Categorias.Count);
        Assert.AreEqual("Trabalho", resultado.Categorias[0].Titulo);
    }

    [TestMethod]
    public async Task ObterNaLixeiraAsync_ComNotaAtiva_DeveRetornarNulo()
    {
        // Organizar
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            AgoraUtc);

        // Agir
        var resultado = await _servico.ObterNaLixeiraAsync(nota.Id);

        // Verificar
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObterNaLixeiraAsync_ComNotaInexistente_DeveRetornarNulo()
    {
        // Agir
        var resultado = await _servico.ObterNaLixeiraAsync(Guid.NewGuid());

        // Verificar
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task RestaurarAsync_ComNotaNaLixeira_DeveLimparExcluidaEmEPreservarDados()
    {
        // Organizar
        var criadaEm = AgoraUtc.AddDays(-3);
        var categoria = AdicionarCategoriaExistente("Trabalho");
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            criadaEm,
            categoria);
        nota.MoverParaLixeira(AgoraUtc.AddDays(-1));

        // Agir
        var resultado = await _servico.RestaurarAsync(nota.Id);

        // Verificar
        Assert.AreEqual(StatusOperacaoNota.Sucesso, resultado.Status);
        Assert.IsNull(nota.ExcluidaEm);
        Assert.AreEqual(AgoraUtc, nota.AtualizadaEm);
        Assert.AreEqual(criadaEm, nota.CriadaEm);
        Assert.AreEqual(1, nota.Categorias.Count);
        Assert.IsFalse(nota.EstaNaLixeira);
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task RestaurarAsync_ComNotaAtiva_DeveRetornarNotaAtivaENaoSalvar()
    {
        // Organizar
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            AgoraUtc);

        // Agir
        var resultado = await _servico.RestaurarAsync(nota.Id);

        // Verificar
        Assert.AreEqual(StatusOperacaoNota.NotaAtiva, resultado.Status);
        Assert.IsFalse(nota.EstaNaLixeira);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task RestaurarAsync_ComNotaInexistente_DeveRetornarNaoEncontrada()
    {
        // Agir
        var resultado = await _servico.RestaurarAsync(Guid.NewGuid());

        // Verificar
        Assert.AreEqual(StatusOperacaoNota.NaoEncontrada, resultado.Status);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task ExcluirDefinitivamenteAsync_ComNotaNaLixeira_DeveRemoverNota()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            AgoraUtc.AddDays(-1),
            categoria);
        nota.MoverParaLixeira(AgoraUtc.AddHours(-1));

        // Agir
        var resultado = await _servico.ExcluirDefinitivamenteAsync(nota.Id);

        // Verificar
        Assert.AreEqual(StatusOperacaoNota.Sucesso, resultado.Status);
        Assert.AreEqual(1, _notaRepositorio.Removidas.Count);
        Assert.IsFalse(_notaRepositorio.Notas.Contains(nota));
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task ExcluirDefinitivamenteAsync_ComNotaAtiva_DeveRetornarNotaAtivaENaoRemover()
    {
        // Organizar
        var nota = AdicionarNotaExistente(
            "Revisar proposta",
            PrioridadeNota.Alta,
            AgoraUtc);

        // Agir
        var resultado = await _servico.ExcluirDefinitivamenteAsync(nota.Id);

        // Verificar
        Assert.AreEqual(StatusOperacaoNota.NotaAtiva, resultado.Status);
        Assert.AreEqual(0, _notaRepositorio.Removidas.Count);
        Assert.IsTrue(_notaRepositorio.Notas.Contains(nota));
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task ExcluirDefinitivamenteAsync_ComNotaInexistente_DeveRetornarNaoEncontrada()
    {
        // Agir
        var resultado = await _servico.ExcluirDefinitivamenteAsync(Guid.NewGuid());

        // Verificar
        Assert.AreEqual(StatusOperacaoNota.NaoEncontrada, resultado.Status);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    private Categoria AdicionarCategoriaExistente(string titulo)
    {
        var categoria = Categoria.Criar(titulo, AgoraUtc);
        _categoriaRepositorio.Categorias.Add(categoria);

        return categoria;
    }

    private Nota AdicionarNotaExistente(
        string titulo,
        PrioridadeNota prioridade,
        DateTime criadaEm,
        params Categoria[] categorias)
    {
        var nota = Nota.Criar(titulo, null, prioridade, criadaEm);

        foreach (var categoria in categorias)
        {
            nota.AdicionarCategoria(categoria);
        }

        _notaRepositorio.Notas.Add(nota);

        return nota;
    }
}
