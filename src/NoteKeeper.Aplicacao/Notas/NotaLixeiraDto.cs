using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.Aplicacao.Notas;

/// <summary>
/// Representa uma nota que está na lixeira.
/// </summary>
/// <param name="Id">Identificador da nota.</param>
/// <param name="Titulo">Título da nota.</param>
/// <param name="Prioridade">Prioridade da nota.</param>
/// <param name="Categorias">Categorias vinculadas à nota.</param>
/// <param name="ExcluidaEm">Data de exclusão em UTC.</param>
public sealed record NotaLixeiraDto(
    Guid Id,
    string Titulo,
    PrioridadeNota Prioridade,
    IReadOnlyList<CategoriaResumoDto> Categorias,
    DateTime ExcluidaEm);
