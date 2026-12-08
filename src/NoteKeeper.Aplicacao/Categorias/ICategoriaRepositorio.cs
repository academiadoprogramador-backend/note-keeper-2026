using NoteKeeper.Dominio.Entidades;

namespace NoteKeeper.Aplicacao.Categorias;

/// <summary>
/// Define as operações de persistência de categorias.
/// </summary>
public interface ICategoriaRepositorio
{
    /// <summary>
    /// Obtém todas as categorias, ordenadas pelo título.
    /// </summary>
    Task<IReadOnlyList<Categoria>> ObterTodasAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém uma categoria pelo identificador.
    /// </summary>
    /// <param name="id">Identificador da categoria.</param>
    /// <param name="cancellationToken">Token de cancelamento da operação.</param>
    /// <param name="rastrear">
    /// Quando falso, usa consulta sem rastreamento para leituras.
    /// </param>
    Task<Categoria?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default,
        bool rastrear = true);

    /// <summary>
    /// Obtém as categorias cujos identificadores foram informados.
    /// </summary>
    Task<IReadOnlyList<Categoria>> ObterPorIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica se já existe uma categoria com o título informado.
    /// </summary>
    /// <param name="titulo">Título a ser comparado.</param>
    /// <param name="ignorarId">
    /// Identificador que deve ser ignorado na verificação, usado na edição.
    /// </param>
    Task<bool> ExisteTituloAsync(
        string titulo,
        Guid? ignorarId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Conta as notas vinculadas à categoria, incluindo as que estão na lixeira.
    /// </summary>
    Task<int> ContarNotasVinculadasAsync(
        Guid categoriaId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém a quantidade de notas ativas vinculadas a cada categoria.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, int>> ObterQuantidadesNotasAtivasAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adiciona uma nova categoria ao contexto de persistência.
    /// </summary>
    void Adicionar(Categoria categoria);

    /// <summary>
    /// Remove uma categoria do contexto de persistência.
    /// </summary>
    void Remover(Categoria categoria);
}
