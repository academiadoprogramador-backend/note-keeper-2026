using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa uma nota na listagem da lixeira.
/// </summary>
public sealed class NotaLixeiraViewModel
{
    /// <summary>Identificador da nota.</summary>
    public Guid Id { get; init; }

    /// <summary>Título da nota.</summary>
    public string Titulo { get; init; } = string.Empty;

    /// <summary>Prioridade da nota.</summary>
    public PrioridadeNota Prioridade { get; init; }

    /// <summary>Títulos das categorias vinculadas.</summary>
    public IReadOnlyList<string> Categorias { get; init; } = [];

    /// <summary>Data de exclusão em UTC.</summary>
    public DateTime ExcluidaEm { get; init; }
}
