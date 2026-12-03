namespace NoteKeeper.Aplicacao.Notas;

/// <summary>
/// Representa o desfecho de uma operação sobre uma nota.
/// </summary>
/// <param name="Status">Desfecho da operação.</param>
public sealed record ResultadoOperacaoNota(StatusOperacaoNota Status);
