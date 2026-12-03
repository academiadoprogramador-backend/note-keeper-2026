using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa a página de listagem de notas com seus filtros.
/// </summary>
public sealed class NotaIndexViewModel
{
    /// <summary>Notas exibidas na listagem.</summary>
    public IReadOnlyList<NotaListaViewModel> Notas { get; init; } = [];

    /// <summary>Categorias disponíveis para o filtro.</summary>
    public IReadOnlyList<CategoriaOpcaoViewModel> Categorias { get; init; } = [];

    /// <summary>Categoria selecionada no filtro, quando válida.</summary>
    public Guid? CategoriaId { get; init; }

    /// <summary>Prioridade selecionada no filtro, quando válida.</summary>
    public PrioridadeNota? Prioridade { get; init; }

    /// <summary>Mensagem exibida quando algum filtro foi ignorado.</summary>
    public string? MensagemFiltroInvalido { get; init; }

    /// <summary>Indica se há pelo menos um filtro válido aplicado.</summary>
    public bool TemFiltros => CategoriaId.HasValue || Prioridade.HasValue;
}
