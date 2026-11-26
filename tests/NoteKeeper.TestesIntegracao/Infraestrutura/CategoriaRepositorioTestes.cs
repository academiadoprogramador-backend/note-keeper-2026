using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Infraestrutura.Repositorios;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Testa as consultas e operações de persistência de categorias.
/// </summary>
[TestClass]
public sealed class CategoriaRepositorioTestes
{
    [TestMethod]
    public async Task ObterTodasAsync_DeveOrdenarPorTitulo()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        await DadosTeste.AdicionarCategoriaAsync(contexto, "Estudos");
        await DadosTeste.AdicionarCategoriaAsync(contexto, "Pessoal");
        contexto.ChangeTracker.Clear();

        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var categorias = await repositorio.ObterTodasAsync();

        // Verificar
        CollectionAssert.AreEqual(
            new[] { "Estudos", "Pessoal", "Trabalho" },
            categorias.Select(categoria => categoria.Titulo).ToArray());
        Assert.AreEqual(0, contexto.ChangeTracker.Entries().Count());
    }

    [TestMethod]
    public async Task ExisteTituloAsync_ComCaixaEEspacosDiferentes_DeveRetornarVerdadeiro()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho Remoto");
        contexto.ChangeTracker.Clear();

        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var existe = await repositorio.ExisteTituloAsync("  trabalho   remoto  ");

        // Verificar
        Assert.IsTrue(existe);
    }

    [TestMethod]
    public async Task ExisteTituloAsync_ComIgnorarId_DeveIgnorarCategoriaAtual()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var categoria = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        contexto.ChangeTracker.Clear();

        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var existeIgnorandoAtual = await repositorio.ExisteTituloAsync(
            "trabalho",
            categoria.Id);
        var existeIgnorandoOutra = await repositorio.ExisteTituloAsync(
            "trabalho",
            Guid.NewGuid());

        // Verificar
        Assert.IsFalse(existeIgnorandoAtual);
        Assert.IsTrue(existeIgnorandoOutra);
    }

    [TestMethod]
    public async Task ContarNotasVinculadasAsync_DeveContarNotasAtivasENaLixeira()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var categoria = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");

        await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota ativa", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, categoria);

        var notaNaLixeira = await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc.AddDays(-1), categoria);
        notaNaLixeira.MoverParaLixeira(DadosTeste.AgoraUtc);
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();

        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var quantidade = await repositorio.ContarNotasVinculadasAsync(categoria.Id);

        // Verificar
        Assert.AreEqual(2, quantidade);
    }

    [TestMethod]
    public async Task ContarNotasVinculadasAsync_ComCategoriaSemNotas_DeveRetornarZero()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var categoria = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        contexto.ChangeTracker.Clear();

        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var quantidade = await repositorio.ContarNotasVinculadasAsync(categoria.Id);

        // Verificar
        Assert.AreEqual(0, quantidade);
    }

    [TestMethod]
    public async Task ObterPorIdAsync_ComCategoriaExistente_DeveRetornarCategoria()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var categoria = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        contexto.ChangeTracker.Clear();

        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var encontrada = await repositorio.ObterPorIdAsync(categoria.Id);

        // Verificar
        Assert.IsNotNull(encontrada);
        Assert.AreEqual(categoria.Id, encontrada.Id);
        Assert.AreEqual("Trabalho", encontrada.Titulo);
        Assert.AreEqual(EntityState.Unchanged, contexto.Entry(encontrada).State);
    }
}
