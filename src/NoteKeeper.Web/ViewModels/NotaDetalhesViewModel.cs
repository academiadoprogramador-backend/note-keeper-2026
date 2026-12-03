using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa os dados exibidos no detalhe de uma nota.
/// </summary>
public sealed class NotaDetalhesViewModel
{
    /// <summary>Identificador da nota.</summary>
    public Guid Id { get; init; }

    /// <summary>Título da nota.</summary>
    public string Titulo { get; init; } = string.Empty;

    /// <summary>Descrição opcional da nota.</summary>
    public string? Descricao { get; init; }

    /// <summary>Prioridade da nota.</summary>
    public PrioridadeNota Prioridade { get; init; }

    /// <summary>Títulos das categorias vinculadas.</summary>
    public IReadOnlyList<string> Categorias { get; init; } = [];

    /// <summary>Data de criação em UTC.</summary>
    public DateTime CriadaEm { get; init; }

    /// <summary>Data da última alteração em UTC.</summary>
    public DateTime AtualizadaEm { get; init; }
}
