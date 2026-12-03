using NoteKeeper.Aplicacao.Categorias;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Excecoes;
using NoteKeeper.TestesUnitarios.Aplicacao.Fakes;

namespace NoteKeeper.TestesUnitarios.Aplicacao;

/// <summary>
/// Testa os casos de uso de gerenciamento de categorias.
/// </summary>
[TestClass]
public sealed class CategoriaServicoTestes
{
    private static readonly DateTime AgoraUtc =
        new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly CategoriaRepositorioFake _repositorio = new();
    private readonly UnidadeDeTrabalhoFake _unidadeDeTrabalho = new();
    private readonly RelogioFixo _relogio = new(AgoraUtc);
    private CategoriaServico _servico = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _servico = new CategoriaServico(
            _repositorio,
            _unidadeDeTrabalho,
            _relogio);
    }

    [TestMethod]
    public async Task CriarAsync_ComTituloComEspacos_DeveNormalizarESalvar()
    {
        // Agir
        var resultado = await _servico.CriarAsync("  Trabalho   Remoto  ");

        // Verificar
        Assert.AreEqual("Trabalho Remoto", resultado.Titulo);
        Assert.AreEqual(AgoraUtc, resultado.CriadaEm);
        Assert.AreEqual(AgoraUtc, resultado.AtualizadaEm);
        Assert.AreEqual(1, _repositorio.Adicionadas.Count);
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task CriarAsync_ComTituloDuplicadoSemDiferenciarCaixa_DeveLancarConflito()
    {
        // Organizar
        AdicionarCategoriaExistente("Trabalho");

        // Agir
        var excecao = await Assert.ThrowsExactlyAsync<ExcecaoConflitoDominio>(
            () => _servico.CriarAsync("trabalho"));

        // Verificar
        Assert.AreEqual(
            CategoriaServico.MensagemTituloDuplicado,
            excecao.Message);
        Assert.AreEqual(0, _repositorio.Adicionadas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task CriarAsync_ComTituloVazio_DeveLancarExcecaoDeValidacao()
    {
        // Agir
        await Assert.ThrowsExactlyAsync<ExcecaoValidacaoDominio>(
            () => _servico.CriarAsync("   "));

        // Verificar
        Assert.AreEqual(0, _repositorio.Adicionadas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task ListarAsync_DeveOrdenarPorTitulo()
    {
        // Organizar
        AdicionarCategoriaExistente("Trabalho");
        AdicionarCategoriaExistente("Estudos");
        AdicionarCategoriaExistente("Pessoal");

        // Agir
        var categorias = await _servico.ListarAsync();

        // Verificar
        CollectionAssert.AreEqual(
            new[] { "Estudos", "Pessoal", "Trabalho" },
            categorias.Select(categoria => categoria.Titulo).ToArray());
    }

    [TestMethod]
    public async Task ListarAsync_ComNotasAtivas_DeveIncluirContagemPorCategoria()
    {
        // Organizar
        var trabalho = AdicionarCategoriaExistente("Trabalho");
        AdicionarCategoriaExistente("Pessoal");
        _repositorio.NotasAtivasPorCategoria[trabalho.Id] = 2;

        // Agir
        var categorias = await _servico.ListarAsync();

        // Verificar
        Assert.AreEqual(
            2,
            categorias.Single(categoria => categoria.Id == trabalho.Id)
                .QuantidadeNotasAtivas);
        Assert.AreEqual(
            0,
            categorias.Single(categoria => categoria.Titulo == "Pessoal")
                .QuantidadeNotasAtivas);
    }

    [TestMethod]
    public async Task ObterAsync_ComCategoriaInexistente_DeveRetornarNulo()
    {
        // Agir
        var categoria = await _servico.ObterAsync(Guid.NewGuid());

        // Verificar
        Assert.IsNull(categoria);
    }

    [TestMethod]
    public async Task ObterParaExclusaoAsync_ComCategoriaSemNotas_DevePermitirExclusao()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");

        // Agir
        var confirmacao = await _servico.ObterParaExclusaoAsync(categoria.Id);

        // Verificar
        Assert.IsNotNull(confirmacao);
        Assert.AreEqual(categoria.Id, confirmacao.Id);
        Assert.AreEqual("Trabalho", confirmacao.Titulo);
        Assert.AreEqual(0, confirmacao.QuantidadeNotas);
        Assert.IsTrue(confirmacao.PodeExcluir);
    }

    [TestMethod]
    public async Task ObterParaExclusaoAsync_ComNotasVinculadas_DeveBloquearExclusao()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");
        _repositorio.NotasPorCategoria[categoria.Id] = 2;

        // Agir
        var confirmacao = await _servico.ObterParaExclusaoAsync(categoria.Id);

        // Verificar
        Assert.IsNotNull(confirmacao);
        Assert.AreEqual(2, confirmacao.QuantidadeNotas);
        Assert.IsFalse(confirmacao.PodeExcluir);
    }

    [TestMethod]
    public async Task ObterParaExclusaoAsync_ComCategoriaInexistente_DeveRetornarNulo()
    {
        // Agir
        var confirmacao = await _servico.ObterParaExclusaoAsync(Guid.NewGuid());

        // Verificar
        Assert.IsNull(confirmacao);
    }

    [TestMethod]
    public async Task RenomearAsync_ComCategoriaExistente_DeveAtualizarTituloEData()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente(
            "Trabalho",
            AgoraUtc.AddDays(-1));
        _relogio.AgoraUtc = AgoraUtc;

        // Agir
        var resultado = await _servico.RenomearAsync(
            categoria.Id,
            "  Trabalho   Remoto ");

        // Verificar
        Assert.IsNotNull(resultado);
        Assert.AreEqual("Trabalho Remoto", resultado.Titulo);
        Assert.AreEqual(AgoraUtc.AddDays(-1), resultado.CriadaEm);
        Assert.AreEqual(AgoraUtc, resultado.AtualizadaEm);
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task RenomearAsync_ComTituloDeOutraCategoria_DeveLancarConflito()
    {
        // Organizar
        AdicionarCategoriaExistente("Trabalho");
        var estudos = AdicionarCategoriaExistente("Estudos");

        // Agir
        var excecao = await Assert.ThrowsExactlyAsync<ExcecaoConflitoDominio>(
            () => _servico.RenomearAsync(estudos.Id, "trabalho"));

        // Verificar
        Assert.AreEqual(
            CategoriaServico.MensagemTituloDuplicado,
            excecao.Message);
        Assert.AreEqual("Estudos", estudos.Titulo);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task RenomearAsync_ComCategoriaInexistente_DeveRetornarNulo()
    {
        // Agir
        var resultado = await _servico.RenomearAsync(
            Guid.NewGuid(),
            "Trabalho");

        // Verificar
        Assert.IsNull(resultado);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task ExcluirAsync_ComCategoriaSemNotas_DeveRemover()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");

        // Agir
        var resultado = await _servico.ExcluirAsync(categoria.Id);

        // Verificar
        Assert.AreEqual(StatusExclusaoCategoria.Excluida, resultado.Status);
        Assert.AreEqual(1, _repositorio.Removidas.Count);
        Assert.AreEqual(0, _repositorio.Categorias.Count);
        Assert.AreEqual(1, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task ExcluirAsync_ComNotasVinculadas_DeveRetornarPossuiNotas()
    {
        // Organizar
        var categoria = AdicionarCategoriaExistente("Trabalho");
        _repositorio.NotasPorCategoria[categoria.Id] = 2;

        // Agir
        var resultado = await _servico.ExcluirAsync(categoria.Id);

        // Verificar
        Assert.AreEqual(
            StatusExclusaoCategoria.PossuiNotas,
            resultado.Status);
        Assert.AreEqual(2, resultado.QuantidadeNotas);
        Assert.AreEqual(0, _repositorio.Removidas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    [TestMethod]
    public async Task ExcluirAsync_ComCategoriaInexistente_DeveRetornarNaoEncontrada()
    {
        // Agir
        var resultado = await _servico.ExcluirAsync(Guid.NewGuid());

        // Verificar
        Assert.AreEqual(
            StatusExclusaoCategoria.NaoEncontrada,
            resultado.Status);
        Assert.AreEqual(0, _unidadeDeTrabalho.Chamadas);
    }

    private Categoria AdicionarCategoriaExistente(
        string titulo,
        DateTime? criadaEm = null)
    {
        var categoria = Categoria.Criar(titulo, criadaEm ?? AgoraUtc);
        _repositorio.Categorias.Add(categoria);

        return categoria;
    }
}
