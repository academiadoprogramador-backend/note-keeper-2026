using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.TestesUnitarios.Dominio;

/// <summary>
/// Garante os valores persistidos do enum de prioridade.
/// </summary>
[TestClass]
public sealed class PrioridadeNotaTestes
{
    [TestMethod]
    public void Valores_DevemSerBaixa1Media2Alta3()
    {
        // Verificar
        Assert.AreEqual(1, (int)PrioridadeNota.Baixa);
        Assert.AreEqual(2, (int)PrioridadeNota.Media);
        Assert.AreEqual(3, (int)PrioridadeNota.Alta);
    }
}
