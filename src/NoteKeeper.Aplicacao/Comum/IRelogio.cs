namespace NoteKeeper.Aplicacao.Comum;

/// <summary>
/// Fornece o instante atual para os casos de uso.
/// </summary>
public interface IRelogio
{
    /// <summary>
    /// Instante atual em UTC.
    /// </summary>
    DateTime AgoraUtc { get; }
}
