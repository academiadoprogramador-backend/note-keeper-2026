using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.Aplicacao.Notas;

/// <summary>
/// Define as operações de persistência de notas.
/// </summary>
public interface INotaRepositorio
{
    /// <summary>
    /// Obtém as notas ativas, com suas categorias, na ordem padrão.
    /// </summary>
    /// <param name="categoriaId">Categoria usada como filtro, quando informada.</param>
    /// <param name="prioridade">Prioridade usada como filtro, quando informada.</param>
    Task<IReadOnlyList<Nota>> ObterAtivasAsync(
        Guid? categoriaId = null,
        PrioridadeNota? prioridade = null,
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
    /// <param name="rastrear">
    /// Quando falso, usa consulta sem rastreamento para leituras.
    /// </param>
    Task<Nota?> ObterPorIdAsync(
        Guid id,
        bool incluirExcluidas = false,
        bool rastrear = true,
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
