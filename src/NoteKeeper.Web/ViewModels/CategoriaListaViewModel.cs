namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa uma categoria na listagem.
/// </summary>
/// <param name="Id">Identificador da categoria.</param>
/// <param name="Titulo">Título da categoria.</param>
public sealed record CategoriaListaViewModel(Guid Id, string Titulo);
