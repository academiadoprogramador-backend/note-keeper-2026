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
    public async Task ObterPorIdsAsync_ComIdsExistentesEInexistente_DeveRetornarExistentes()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var trabalho = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        var estudos = await DadosTeste.AdicionarCategoriaAsync(contexto, "Estudos");
        contexto.ChangeTracker.Clear();

        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var categorias = await repositorio.ObterPorIdsAsync(
            [trabalho.Id, estudos.Id, Guid.NewGuid()]);

        // Verificar
        Assert.AreEqual(2, categorias.Count);
        CollectionAssert.AreEquivalent(
            new[] { trabalho.Id, estudos.Id },
            categorias.Select(categoria => categoria.Id).ToArray());
    }

    [TestMethod]
    public async Task ObterQuantidadesNotasAtivasAsync_DeveContarApenasAtivasPorCategoria()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var trabalho = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        var pessoal = await DadosTeste.AdicionarCategoriaAsync(contexto, "Pessoal");

        await DadosTeste.AdicionarNotaAsync(
            contexto, "Trabalho ativa 1", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            contexto, "Trabalho ativa 2", PrioridadeNota.Media,
            DadosTeste.AgoraUtc.AddDays(-1), trabalho);

        var naLixeira = await DadosTeste.AdicionarNotaAsync(
            contexto, "Trabalho na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc.AddDays(-2), trabalho);
        naLixeira.MoverParaLixeira(DadosTeste.AgoraUtc);
        await contexto.SaveChangesAsync();

        contexto.ChangeTracker.Clear();
        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var contagens = await repositorio.ObterQuantidadesNotasAtivasAsync();

        // Verificar
        Assert.AreEqual(2, contagens[trabalho.Id]);
        Assert.IsFalse(contagens.ContainsKey(pessoal.Id));
    }

    [TestMethod]
    public async Task ObterQuantidadesNotasAtivasAsync_SemNotas_DeveRetornarVazio()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        contexto.ChangeTracker.Clear();

        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var contagens = await repositorio.ObterQuantidadesNotasAtivasAsync();

        // Verificar
        Assert.AreEqual(0, contagens.Count);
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

    [TestMethod]
    public async Task ObterPorIdAsync_SemRastreamento_DeveRetornarEntidadeDestacada()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            contexto, "Trabalho");
        contexto.ChangeTracker.Clear();

        var repositorio = new CategoriaRepositorio(contexto);

        // Agir
        var encontrada = await repositorio.ObterPorIdAsync(
            categoria.Id,
            rastrear: false);

        // Verificar
        Assert.IsNotNull(encontrada);
        Assert.AreEqual(categoria.Id, encontrada.Id);
        Assert.AreEqual(EntityState.Detached, contexto.Entry(encontrada).State);
    }
}
