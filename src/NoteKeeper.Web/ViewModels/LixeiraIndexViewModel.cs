namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa a página de listagem da lixeira.
/// </summary>
public sealed class LixeiraIndexViewModel
{
    /// <summary>Notas exibidas na lixeira.</summary>
    public IReadOnlyList<NotaLixeiraViewModel> Notas { get; init; } = [];
}
