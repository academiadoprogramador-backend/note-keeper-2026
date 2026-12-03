namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa a confirmação de envio de uma nota para a lixeira.
/// </summary>
public sealed class NotaExclusaoViewModel
{
    /// <summary>Identificador da nota.</summary>
    public Guid Id { get; init; }

    /// <summary>Título da nota.</summary>
    public string Titulo { get; init; } = string.Empty;

    /// <summary>Títulos das categorias vinculadas.</summary>
    public IReadOnlyList<string> Categorias { get; init; } = [];
}
