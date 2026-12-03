namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa uma categoria disponível para seleção em formulários.
/// </summary>
/// <param name="Id">Identificador da categoria.</param>
/// <param name="Titulo">Título da categoria.</param>
public sealed record CategoriaOpcaoViewModel(Guid Id, string Titulo);
