namespace NoteKeeper.Aplicacao.Notas;

/// <summary>
/// Representa uma categoria vinculada a uma nota para exibição.
/// </summary>
/// <param name="Id">Identificador da categoria.</param>
/// <param name="Titulo">Título da categoria.</param>
public sealed record CategoriaResumoDto(Guid Id, string Titulo);
