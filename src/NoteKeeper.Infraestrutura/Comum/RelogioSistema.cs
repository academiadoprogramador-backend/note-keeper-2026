using NoteKeeper.Aplicacao.Comum;

namespace NoteKeeper.Infraestrutura.Comum;

/// <summary>
/// Implementa o relógio com a data e hora do sistema em UTC.
/// </summary>
public sealed class RelogioSistema : IRelogio
{
    /// <inheritdoc />
    public DateTime AgoraUtc => DateTime.UtcNow;
}
