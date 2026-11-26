using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Excecoes;

namespace NoteKeeper.TestesUnitarios.Dominio;

/// <summary>
/// Testa as invariantes e a normalização da entidade <see cref="Categoria"/>.
/// </summary>
[TestClass]
public sealed class CategoriaTestes
{
    private static readonly DateTime AgoraUtc =
        new(2026, 11, 26, 12, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public void Criar_ComTituloValido_DeveNormalizarTitulo()
    {
        // Agir
        var categoria = Categoria.Criar("Trabalho", AgoraUtc);

        // Verificar
        Assert.AreNotEqual(Guid.Empty, categoria.Id);
        Assert.AreEqual("Trabalho", categoria.Titulo);
        Assert.AreEqual("TRABALHO", categoria.TituloNormalizado);
        Assert.AreEqual(AgoraUtc, categoria.CriadaEm);
        Assert.AreEqual(AgoraUtc, categoria.AtualizadaEm);
        Assert.AreEqual(0, categoria.Notas.Count);
    }

    [TestMethod]
    public void Criar_ComEspacosInternos_DeveColapsarEspacos()
    {
        // Agir
        var categoria = Categoria.Criar("  Trabalho   Remoto  ", AgoraUtc);

        // Verificar
        Assert.AreEqual("Trabalho Remoto", categoria.Titulo);
        Assert.AreEqual("TRABALHO REMOTO", categoria.TituloNormalizado);
    }

    [TestMethod]
    public void Criar_ComTituloEmMinusculas_DeveGerarTituloNormalizadoEmMaiusculas()
    {
        // Agir
        var categoria = Categoria.Criar("pessoal", AgoraUtc);

        // Verificar
        Assert.AreEqual("pessoal", categoria.Titulo);
        Assert.AreEqual("PESSOAL", categoria.TituloNormalizado);
    }

    [TestMethod]
    public void Criar_ComTituloVazio_DeveLancarExcecao()
    {
        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            Categoria.Criar("   ", AgoraUtc));
    }

    [TestMethod]
    public void Criar_ComTituloAcimaDe60Caracteres_DeveLancarExcecao()
    {
        // Organizar
        var titulo = new string('a', Categoria.TamanhoMaximoTitulo + 1);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            Categoria.Criar(titulo, AgoraUtc));
    }

    [TestMethod]
    public void Criar_ComDataSemUtc_DeveLancarExcecao()
    {
        // Organizar
        var dataSemUtc = DateTime.SpecifyKind(AgoraUtc, DateTimeKind.Unspecified);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            Categoria.Criar("Trabalho", dataSemUtc));
    }

    [TestMethod]
    public void Renomear_ComDadosValidos_DeveAtualizarTituloNormalizadoEAtualizadaEm()
    {
        // Organizar
        var categoria = Categoria.Criar("Trabalho", AgoraUtc);
        var depois = AgoraUtc.AddHours(1);

        // Agir
        categoria.Renomear("  Trabalho   Remoto  ", depois);

        // Verificar
        Assert.AreEqual("Trabalho Remoto", categoria.Titulo);
        Assert.AreEqual("TRABALHO REMOTO", categoria.TituloNormalizado);
        Assert.AreEqual(AgoraUtc, categoria.CriadaEm);
        Assert.AreEqual(depois, categoria.AtualizadaEm);
    }

    [TestMethod]
    public void Renomear_ComTituloInvalido_DeveLancarExcecao()
    {
        // Organizar
        var categoria = Categoria.Criar("Trabalho", AgoraUtc);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            categoria.Renomear("   ", AgoraUtc.AddHours(1)));
    }

    [TestMethod]
    public void NormalizarTituloParaComparacao_ComCaixaDiferente_DeveRetornarMesmoValor()
    {
        // Agir
        var primeiro = Categoria.NormalizarTituloParaComparacao("  Trabalho   Remoto ");
        var segundo = Categoria.NormalizarTituloParaComparacao("TRABALHO REMOTO");

        // Verificar
        Assert.AreEqual(primeiro, segundo);
        Assert.AreEqual("TRABALHO REMOTO", primeiro);
    }
}
