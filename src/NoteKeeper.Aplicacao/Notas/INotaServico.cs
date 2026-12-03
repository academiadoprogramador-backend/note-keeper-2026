using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.Aplicacao.Notas;

/// <summary>
/// Define os casos de uso de gerenciamento de notas ativas.
/// </summary>
public interface INotaServico
{
    /// <summary>
    /// Lista as notas ativas na ordem padrão, opcionalmente filtradas.
    /// </summary>
    /// <param name="categoriaId">Categoria usada como filtro, quando informada.</param>
    /// <param name="prioridade">Prioridade usada como filtro, quando informada.</param>
    Task<IReadOnlyList<NotaDto>> ListarAsync(
        Guid? categoriaId = null,
        PrioridadeNota? prioridade = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém uma nota ativa pelo identificador.
    /// </summary>
    /// <returns>A nota encontrada ou <c>null</c> quando não existe ou está na lixeira.</returns>
    Task<NotaDto?> ObterAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cria uma nota com as categorias informadas.
    /// </summary>
    /// <exception cref="Dominio.Excecoes.ExcecaoValidacaoDominio">
    /// Lançada quando os dados da nota ou as categorias são inválidos.
    /// </exception>
    Task<NotaDto> CriarAsync(
        string titulo,
        string? descricao,
        PrioridadeNota prioridade,
        IReadOnlyCollection<Guid> categoriaIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atualiza uma nota ativa e seus vínculos com categorias.
    /// </summary>
    /// <returns>A nota atualizada ou <c>null</c> quando não existe ou está na lixeira.</returns>
    /// <exception cref="Dominio.Excecoes.ExcecaoValidacaoDominio">
    /// Lançada quando os dados da nota ou as categorias são inválidos.
    /// </exception>
    Task<NotaDto?> EditarAsync(
        Guid id,
        string titulo,
        string? descricao,
        PrioridadeNota prioridade,
        IReadOnlyCollection<Guid> categoriaIds,
        CancellationToken cancellationToken = default);
}
