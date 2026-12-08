using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa o formulário de criação ou edição de nota.
/// </summary>
public sealed class NotaFormularioViewModel
{
    /// <summary>Tamanho máximo do título de uma nota.</summary>
    public const int TamanhoMaximoTitulo = 120;

    /// <summary>Tamanho máximo da descrição de uma nota.</summary>
    public const int TamanhoMaximoDescricao = 2000;

    /// <summary>Identificador da nota em edição.</summary>
    [BindNever]
    public Guid? Id { get; set; }

    /// <summary>Título informado pelo usuário.</summary>
    [Display(Name = "Título")]
    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(
        TamanhoMaximoTitulo,
        ErrorMessage = "O título deve ter no máximo 120 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Descrição opcional informada pelo usuário.</summary>
    [Display(Name = "Descrição")]
    [StringLength(
        TamanhoMaximoDescricao,
        ErrorMessage = "A descrição deve ter no máximo 2.000 caracteres.")]
    public string? Descricao { get; set; }

    /// <summary>Prioridade selecionada, convertida pelo controller.</summary>
    [Display(Name = "Prioridade")]
    [Required(ErrorMessage = "Informe a prioridade.")]
    public string? Prioridade { get; set; }

    /// <summary>Categorias selecionadas no formulário.</summary>
    public List<Guid> CategoriasSelecionadas { get; set; } = [];

    /// <summary>Categorias disponíveis para seleção.</summary>
    [BindNever]
    public IReadOnlyList<CategoriaOpcaoViewModel> CategoriasDisponiveis { get; set; } = [];
}
