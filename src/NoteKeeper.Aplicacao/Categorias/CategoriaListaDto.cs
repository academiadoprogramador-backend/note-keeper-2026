namespace NoteKeeper.Aplicacao.Categorias;

/// <summary>
/// Representa os dados de uma categoria na listagem, com a contagem de notas ativas.
/// </summary>
/// <param name="Id">Identificador da categoria.</param>
/// <param name="Titulo">Título normalizado da categoria.</param>
/// <param name="QuantidadeNotasAtivas">Quantidade de notas ativas vinculadas.</param>
public sealed record CategoriaListaDto(
    Guid Id,
    string Titulo,
    int QuantidadeNotasAtivas);
