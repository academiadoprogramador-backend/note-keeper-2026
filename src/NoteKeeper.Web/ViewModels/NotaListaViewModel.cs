using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa uma nota na listagem.
/// </summary>
public sealed class NotaListaViewModel
{
    /// <summary>Identificador da nota.</summary>
    public Guid Id { get; init; }

    /// <summary>Título da nota.</summary>
    public string Titulo { get; init; } = string.Empty;

    /// <summary>Prioridade da nota.</summary>
    public PrioridadeNota Prioridade { get; init; }

    /// <summary>Títulos das categorias vinculadas.</summary>
    public IReadOnlyList<string> Categorias { get; init; } = [];

    /// <summary>Data da última alteração em UTC.</summary>
    public DateTime AtualizadaEm { get; init; }
}
