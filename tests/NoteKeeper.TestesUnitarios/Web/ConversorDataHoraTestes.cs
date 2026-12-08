using Microsoft.Extensions.Logging.Abstractions;
using NoteKeeper.Web.Infraestrutura;

namespace NoteKeeper.TestesUnitarios.Web;

/// <summary>
/// Testa a conversão e a formatação de datas no fuso configurado.
/// </summary>
[TestClass]
public sealed class ConversorDataHoraTestes
{
    private static readonly DateTime DataUtc =
        new(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public void Exibir_ComFusoDeSaoPaulo_DeveConverterParaHorarioLocal()
    {
        // Organizar
        var fuso = TimeZoneInfo.FindSystemTimeZoneById(
            ConversorDataHora.FusoHorarioPadrao);
        var conversor = new ConversorDataHora(fuso);

        // Agir
        var exibicao = conversor.Exibir(DataUtc);

        // Verificar
        Assert.AreEqual("10/01/2026 09:00", exibicao);
    }

    [TestMethod]
    public void Exibir_ComFusoUtc_DeveManterHorarioUtc()
    {
        // Organizar
        var conversor = new ConversorDataHora(TimeZoneInfo.Utc);

        // Agir
        var exibicao = conversor.Exibir(DataUtc);

        // Verificar
        Assert.AreEqual("10/01/2026 12:00", exibicao);
    }

    [TestMethod]
    public void ParaLocal_ComDataSemFuso_DeveTratarComoUtc()
    {
        // Organizar
        var dataSemFuso = new DateTime(2026, 1, 10, 12, 0, 0);
        var conversor = new ConversorDataHora(TimeZoneInfo.Utc);

        // Agir
        var local = conversor.ParaLocal(dataSemFuso);

        // Verificar
        Assert.AreEqual(DataUtc, local);
    }

    [TestMethod]
    public void Criar_ComFusoInvalido_DeveUsarUtc()
    {
        // Agir
        var conversor = ConversorDataHora.Criar(
            "Fuso/Inexistente",
            NullLogger.Instance);

        var exibicao = conversor.Exibir(DataUtc);

        // Verificar
        Assert.AreEqual("10/01/2026 12:00", exibicao);
    }

    [TestMethod]
    public void Criar_SemFusoConfigurado_DeveUsarFusoPadrao()
    {
        // Agir
        var conversor = ConversorDataHora.Criar(
            null,
            NullLogger.Instance);

        var exibicao = conversor.Exibir(DataUtc);

        // Verificar
        Assert.AreEqual("10/01/2026 09:00", exibicao);
    }
}
