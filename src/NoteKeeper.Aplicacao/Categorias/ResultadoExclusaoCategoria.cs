namespace NoteKeeper.Aplicacao.Categorias;

/// <summary>
/// Representa o desfecho da exclusão de uma categoria.
/// </summary>
/// <param name="Status">Desfecho da operação.</param>
/// <param name="QuantidadeNotas">
/// Quantidade de notas vinculadas quando o status é <see cref="StatusExclusaoCategoria.PossuiNotas"/>.
/// </param>
public sealed record ResultadoExclusaoCategoria(
    StatusExclusaoCategoria Status,
    int QuantidadeNotas = 0);
