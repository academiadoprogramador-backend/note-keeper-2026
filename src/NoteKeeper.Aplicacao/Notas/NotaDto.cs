using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.Aplicacao.Notas;

/// <summary>
/// Representa os dados de uma nota para exibição.
/// </summary>
/// <param name="Id">Identificador da nota.</param>
/// <param name="Titulo">Título da nota.</param>
/// <param name="Descricao">Descrição opcional da nota.</param>
/// <param name="Prioridade">Prioridade da nota.</param>
/// <param name="Categorias">Categorias vinculadas à nota.</param>
/// <param name="CriadaEm">Data de criação em UTC.</param>
/// <param name="AtualizadaEm">Data da última alteração em UTC.</param>
public sealed record NotaDto(
    Guid Id,
    string Titulo,
    string? Descricao,
    PrioridadeNota Prioridade,
    IReadOnlyList<CategoriaResumoDto> Categorias,
    DateTime CriadaEm,
    DateTime AtualizadaEm);
