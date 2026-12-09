namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa uma categoria disponível para seleção na sidebar.
/// </summary>
/// <param name="Id">Identificador da categoria.</param>
/// <param name="Titulo">Título da categoria.</param>
/// <param name="QuantidadeNotasAtivas">Quantidade de notas ativas vinculadas.</param>
public sealed record CategoriaOpcaoViewModel(
    Guid Id,
    string Titulo,
    int QuantidadeNotasAtivas);
