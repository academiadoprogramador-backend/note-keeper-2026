using NoteKeeper.Aplicacao.Comum;

namespace NoteKeeper.TestesUnitarios.Aplicacao.Fakes;

/// <summary>
/// Relógio com instante controlado pelos testes.
/// </summary>
internal sealed class RelogioFixo : IRelogio
{
    public RelogioFixo(DateTime agoraUtc)
    {
        AgoraUtc = agoraUtc;
    }

    /// <inheritdoc />
    public DateTime AgoraUtc { get; set; }
}
