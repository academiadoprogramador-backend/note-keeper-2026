using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa o formulário de criação ou edição de categoria.
/// </summary>
public sealed class CategoriaFormularioViewModel
{
    /// <summary>Tamanho máximo do título de uma categoria.</summary>
    public const int TamanhoMaximoTitulo = 60;

    /// <summary>Identificador da categoria em edição.</summary>
    [BindNever]
    public Guid? Id { get; set; }

    /// <summary>Título informado pelo usuário.</summary>
    [Display(Name = "Título")]
    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(
        TamanhoMaximoTitulo,
        ErrorMessage = "O título deve ter no máximo 60 caracteres.")]
    public string Titulo { get; set; } = string.Empty;
}
