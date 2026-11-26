using NoteKeeper.Dominio.Entidades;

namespace NoteKeeper.Aplicacao.Notas;

/// <summary>
/// Define as operações de persistência de notas.
/// </summary>
public interface INotaRepositorio
{
    /// <summary>
    /// Obtém as notas ativas, com suas categorias, na ordem padrão.
    /// </summary>
    Task<IReadOnlyList<Nota>> ObterAtivasAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém as notas que estão na lixeira, com suas categorias.
    /// </summary>
    Task<IReadOnlyList<Nota>> ObterNaLixeiraAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém uma nota pelo identificador.
    /// </summary>
    /// <param name="id">Identificador da nota.</param>
    /// <param name="incluirExcluidas">
    /// Quando verdadeiro, também retorna notas que estão na lixeira.
    /// </param>
    Task<Nota?> ObterPorIdAsync(
        Guid id,
        bool incluirExcluidas = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adiciona uma nova nota ao contexto de persistência.
    /// </summary>
    void Adicionar(Nota nota);

    /// <summary>
    /// Remove uma nota do contexto de persistência.
    /// </summary>
    void Remover(Nota nota);
}
