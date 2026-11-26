using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Infraestrutura.Persistencia.Semeadura;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Verifica o seed de desenvolvimento.
/// </summary>
[TestClass]
public sealed class SemeadorDesenvolvimentoTestes
{
    [TestMethod]
    public async Task SemearAsync_ComBancoVazio_DeveCriarDadosDeExemplo()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        // Agir
        await SemeadorDesenvolvimento.SemearAsync(contexto, NullLogger.Instance);

        // Verificar
        contexto.ChangeTracker.Clear();
        Assert.AreEqual(3, await contexto.Categorias.CountAsync());
        Assert.AreEqual(5, await contexto.Notas.CountAsync());
        Assert.AreEqual(1, await contexto.Notas.CountAsync(nota =>
            nota.ExcluidaEm != null));
        Assert.IsTrue(await contexto.NotaCategorias.AnyAsync());
    }

    [TestMethod]
    public async Task SemearAsync_ComBancoJaPopulado_NaoDeveDuplicarDados()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        await SemeadorDesenvolvimento.SemearAsync(contexto, NullLogger.Instance);

        // Agir
        await SemeadorDesenvolvimento.SemearAsync(contexto, NullLogger.Instance);

        // Verificar
        contexto.ChangeTracker.Clear();
        Assert.AreEqual(3, await contexto.Categorias.CountAsync());
        Assert.AreEqual(5, await contexto.Notas.CountAsync());
    }
}
