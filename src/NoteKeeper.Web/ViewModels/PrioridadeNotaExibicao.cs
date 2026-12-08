using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Centraliza os textos e classes CSS de exibição das prioridades.
/// </summary>
public static class PrioridadeNotaExibicao
{
    /// <summary>Prioridades disponíveis, na ordem de exibição.</summary>
    public static IReadOnlyList<PrioridadeNota> Todas { get; } =
        [PrioridadeNota.Baixa, PrioridadeNota.Media, PrioridadeNota.Alta];

    /// <summary>
    /// Obtém o nome da prioridade em português.
    /// </summary>
    public static string ObterNome(PrioridadeNota prioridade)
    {
        return prioridade switch
        {
            PrioridadeNota.Baixa => "Baixa",
            PrioridadeNota.Media => "Média",
            PrioridadeNota.Alta => "Alta",
            _ => prioridade.ToString()
        };
    }

    /// <summary>
    /// Obtém a classe CSS do badge da prioridade.
    /// </summary>
    public static string ObterClasseCss(PrioridadeNota prioridade)
    {
        return prioridade switch
        {
            PrioridadeNota.Baixa => "nota-prioridade-baixa",
            PrioridadeNota.Media => "nota-prioridade-media",
            PrioridadeNota.Alta => "nota-prioridade-alta",
            _ => "nota-prioridade-baixa"
        };
    }

    /// <summary>
    /// Obtém a classe CSS do card de nota conforme a prioridade.
    /// </summary>
    public static string ObterClasseCard(PrioridadeNota prioridade)
    {
        return prioridade switch
        {
            PrioridadeNota.Baixa => "nota-card--baixa",
            PrioridadeNota.Media => "nota-card--media",
            PrioridadeNota.Alta => "nota-card--alta",
            _ => "nota-card--baixa"
        };
    }
}
