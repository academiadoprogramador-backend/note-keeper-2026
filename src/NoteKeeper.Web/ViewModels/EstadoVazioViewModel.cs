namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa o estado vazio de uma listagem.
/// </summary>
public sealed class EstadoVazioViewModel
{
    /// <summary>Título exibido no estado vazio.</summary>
    public string Titulo { get; init; } = string.Empty;

    /// <summary>Mensagem explicativa exibida no estado vazio.</summary>
    public string Mensagem { get; init; } = string.Empty;

    /// <summary>Texto da chamada para ação.</summary>
    public string TextoAcao { get; init; } = string.Empty;

    /// <summary>Controller da chamada para ação.</summary>
    public string Controlador { get; init; } = string.Empty;

    /// <summary>Action da chamada para ação.</summary>
    public string Acao { get; init; } = string.Empty;

    /// <summary>Ícone decorativo do estado vazio.</summary>
    public string Icone { get; init; } = "bi-journal-text";

    /// <summary>Ícone decorativo da chamada para ação.</summary>
    public string IconeAcao { get; init; } = "bi-plus-circle";
}
