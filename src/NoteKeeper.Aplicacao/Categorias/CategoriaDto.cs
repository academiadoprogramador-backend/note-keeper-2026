namespace NoteKeeper.Aplicacao.Categorias;

/// <summary>
/// Representa os dados de uma categoria para exibição.
/// </summary>
/// <param name="Id">Identificador da categoria.</param>
/// <param name="Titulo">Título normalizado da categoria.</param>
/// <param name="CriadaEm">Data de criação em UTC.</param>
/// <param name="AtualizadaEm">Data da última alteração em UTC.</param>
public sealed record CategoriaDto(
    Guid Id,
    string Titulo,
    DateTime CriadaEm,
    DateTime AtualizadaEm);
