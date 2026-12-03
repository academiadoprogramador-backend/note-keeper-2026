namespace NoteKeeper.Aplicacao.Categorias;

/// <summary>
/// Define os casos de uso de gerenciamento de categorias.
/// </summary>
public interface ICategoriaServico
{
    /// <summary>
    /// Lista todas as categorias, ordenadas pelo título, com a quantidade de notas ativas.
    /// </summary>
    Task<IReadOnlyList<CategoriaListaDto>> ListarAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém uma categoria pelo identificador.
    /// </summary>
    /// <returns>A categoria encontrada ou <c>null</c> quando não existe.</returns>
    Task<CategoriaDto?> ObterAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém os dados necessários para confirmar a exclusão de uma categoria.
    /// </summary>
    /// <returns>
    /// Os dados da confirmação ou <c>null</c> quando a categoria não existe.
    /// </returns>
    Task<CategoriaExclusaoDto?> ObterParaExclusaoAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cria uma categoria com o título informado.
    /// </summary>
    /// <exception cref="Dominio.Excecoes.ExcecaoConflitoDominio">
    /// Lançada quando já existe uma categoria com o mesmo título.
    /// </exception>
    Task<CategoriaDto> CriarAsync(
        string titulo,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Renomeia uma categoria existente.
    /// </summary>
    /// <returns>A categoria atualizada ou <c>null</c> quando não existe.</returns>
    /// <exception cref="Dominio.Excecoes.ExcecaoConflitoDominio">
    /// Lançada quando já existe outra categoria com o mesmo título.
    /// </exception>
    Task<CategoriaDto?> RenomearAsync(
        Guid id,
        string titulo,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Exclui uma categoria que não possua notas vinculadas.
    /// </summary>
    Task<ResultadoExclusaoCategoria> ExcluirAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
