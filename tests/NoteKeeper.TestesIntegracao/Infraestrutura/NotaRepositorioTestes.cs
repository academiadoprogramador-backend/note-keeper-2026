using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Infraestrutura.Repositorios;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Testa as consultas e operações de persistência de notas.
/// </summary>
[TestClass]
public sealed class NotaRepositorioTestes
{
    [TestMethod]
    public async Task ObterAtivasAsync_DeveRetornarSomenteAtivasComCategoriasEOrdenadas()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        var trabalho = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        var pessoal = await DadosTeste.AdicionarCategoriaAsync(contexto, "Pessoal");

        var baixaAntiga = await DadosTeste.AdicionarNotaAsync(
            contexto, "Baixa antiga", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc.AddDays(-3), pessoal);
        var mediaRecente = await DadosTeste.AdicionarNotaAsync(
            contexto, "Media recente", PrioridadeNota.Media,
            DadosTeste.AgoraUtc.AddDays(-1), trabalho);
        var altaAntiga = await DadosTeste.AdicionarNotaAsync(
            contexto, "Alta antiga", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc.AddDays(-2), trabalho, pessoal);
        var altaRecente = await DadosTeste.AdicionarNotaAsync(
            contexto, "Alta recente", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, trabalho);

        var naLixeira = await DadosTeste.AdicionarNotaAsync(
            contexto, "Na lixeira", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc.AddDays(-4), pessoal);
        naLixeira.MoverParaLixeira(DadosTeste.AgoraUtc);
        await contexto.SaveChangesAsync();

        contexto.ChangeTracker.Clear();
        var repositorio = new NotaRepositorio(contexto);

        // Agir
        var notas = await repositorio.ObterAtivasAsync();

        // Verificar
        CollectionAssert.AreEqual(
            new[] { altaRecente.Id, altaAntiga.Id, mediaRecente.Id, baixaAntiga.Id },
            notas.Select(nota => nota.Id).ToArray());

        Assert.IsTrue(notas.All(nota => nota.ExcluidaEm == null));
        Assert.AreEqual(2, notas.Single(nota => nota.Id == altaAntiga.Id).Categorias.Count);
        Assert.AreEqual(0, contexto.ChangeTracker.Entries().Count());
    }

    [TestMethod]
    public async Task ObterAtivasAsync_ComCategoriaId_DeveRetornarSomenteDaCategoria()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        var trabalho = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        var pessoal = await DadosTeste.AdicionarCategoriaAsync(contexto, "Pessoal");

        await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota de trabalho", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota pessoal", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, pessoal);
        await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota sem categoria", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc);

        contexto.ChangeTracker.Clear();
        var repositorio = new NotaRepositorio(contexto);

        // Agir
        var notas = await repositorio.ObterAtivasAsync(trabalho.Id);

        // Verificar
        Assert.AreEqual(1, notas.Count);
        Assert.AreEqual("Nota de trabalho", notas[0].Titulo);
    }

    [TestMethod]
    public async Task ObterAtivasAsync_ComPrioridade_DeveRetornarSomenteDaPrioridade()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        await DadosTeste.AdicionarNotaAsync(
            contexto, "Alta", PrioridadeNota.Alta, DadosTeste.AgoraUtc);
        await DadosTeste.AdicionarNotaAsync(
            contexto, "Media", PrioridadeNota.Media, DadosTeste.AgoraUtc);
        await DadosTeste.AdicionarNotaAsync(
            contexto, "Baixa", PrioridadeNota.Baixa, DadosTeste.AgoraUtc);

        contexto.ChangeTracker.Clear();
        var repositorio = new NotaRepositorio(contexto);

        // Agir
        var notas = await repositorio.ObterAtivasAsync(
            prioridade: PrioridadeNota.Media);

        // Verificar
        Assert.AreEqual(1, notas.Count);
        Assert.AreEqual("Media", notas[0].Titulo);
        Assert.AreEqual(PrioridadeNota.Media, notas[0].Prioridade);
    }

    [TestMethod]
    public async Task ObterAtivasAsync_ComCategoriaEPrioridade_DeveCombinarFiltros()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        var trabalho = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        var pessoal = await DadosTeste.AdicionarCategoriaAsync(contexto, "Pessoal");

        await DadosTeste.AdicionarNotaAsync(
            contexto, "Trabalho alta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            contexto, "Trabalho baixa", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc, trabalho);
        await DadosTeste.AdicionarNotaAsync(
            contexto, "Pessoal alta", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc, pessoal);

        contexto.ChangeTracker.Clear();
        var repositorio = new NotaRepositorio(contexto);

        // Agir
        var notas = await repositorio.ObterAtivasAsync(
            trabalho.Id,
            PrioridadeNota.Alta);

        // Verificar
        Assert.AreEqual(1, notas.Count);
        Assert.AreEqual("Trabalho alta", notas[0].Titulo);
    }

    [TestMethod]
    public async Task ObterNaLixeiraAsync_DeveRetornarSomenteNotasNaLixeiraComCategorias()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var pessoal = await DadosTeste.AdicionarCategoriaAsync(contexto, "Pessoal");

        await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota ativa", PrioridadeNota.Baixa);

        var excluidaAntes = await DadosTeste.AdicionarNotaAsync(
            contexto, "Excluida antes", PrioridadeNota.Media,
            DadosTeste.AgoraUtc.AddDays(-3), pessoal);
        excluidaAntes.MoverParaLixeira(DadosTeste.AgoraUtc.AddDays(-2));

        var excluidaDepois = await DadosTeste.AdicionarNotaAsync(
            contexto, "Excluida depois", PrioridadeNota.Alta,
            DadosTeste.AgoraUtc.AddDays(-1), pessoal);
        excluidaDepois.MoverParaLixeira(DadosTeste.AgoraUtc);

        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();
        var repositorio = new NotaRepositorio(contexto);

        // Agir
        var notas = await repositorio.ObterNaLixeiraAsync();

        // Verificar
        CollectionAssert.AreEqual(
            new[] { excluidaDepois.Id, excluidaAntes.Id },
            notas.Select(nota => nota.Id).ToArray());

        Assert.IsTrue(notas.All(nota => nota.ExcluidaEm != null));
        Assert.IsTrue(notas.All(nota => nota.Categorias.Count == 1));
        Assert.AreEqual(0, contexto.ChangeTracker.Entries().Count());
    }

    [TestMethod]
    public async Task ObterPorIdAsync_ComNotaNaLixeiraESemIncluirExcluidas_DeveRetornarNulo()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var nota = await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota na lixeira", PrioridadeNota.Baixa);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();

        var repositorio = new NotaRepositorio(contexto);

        // Agir
        var encontrada = await repositorio.ObterPorIdAsync(nota.Id);

        // Verificar
        Assert.IsNull(encontrada);
    }

    [TestMethod]
    public async Task ObterPorIdAsync_ComIncluirExcluidas_DeveRetornarNotaComCategoriasERastreamento()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var categoria = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        var nota = await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota na lixeira", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc, categoria);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc.AddHours(1));
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();

        var repositorio = new NotaRepositorio(contexto);

        // Agir
        var encontrada = await repositorio.ObterPorIdAsync(
            nota.Id,
            incluirExcluidas: true);

        // Verificar
        Assert.IsNotNull(encontrada);
        Assert.AreEqual(nota.Id, encontrada.Id);
        Assert.IsTrue(encontrada.EstaNaLixeira);
        Assert.AreEqual(1, encontrada.Categorias.Count);
        Assert.AreEqual(EntityState.Unchanged, contexto.Entry(encontrada).State);
    }

    [TestMethod]
    public async Task ObterPorIdAsync_SemRastreamento_DeveRetornarEntidadeDestacada()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var categoria = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        var nota = await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota de leitura", PrioridadeNota.Media,
            DadosTeste.AgoraUtc, categoria);
        contexto.ChangeTracker.Clear();

        var repositorio = new NotaRepositorio(contexto);

        // Agir
        var encontrada = await repositorio.ObterPorIdAsync(
            nota.Id,
            rastrear: false);

        // Verificar
        Assert.IsNotNull(encontrada);
        Assert.AreEqual(nota.Id, encontrada.Id);
        Assert.AreEqual(1, encontrada.Categorias.Count);
        Assert.AreEqual(EntityState.Detached, contexto.Entry(encontrada).State);
    }

    [TestMethod]
    public async Task ObterPorIdAsync_ComNotaAtiva_DeveRetornarNota()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var nota = await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota ativa", PrioridadeNota.Media);
        contexto.ChangeTracker.Clear();

        var repositorio = new NotaRepositorio(contexto);

        // Agir
        var encontrada = await repositorio.ObterPorIdAsync(nota.Id);

        // Verificar
        Assert.IsNotNull(encontrada);
        Assert.AreEqual(nota.Id, encontrada.Id);
        Assert.IsFalse(encontrada.EstaNaLixeira);
    }

    [TestMethod]
    public async Task Remover_ComNotaVinculada_DeveExcluirNotaEVinculosPorCascade()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;
        var categoria = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        var nota = await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota a excluir", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc, categoria);
        contexto.ChangeTracker.Clear();

        var repositorio = new NotaRepositorio(contexto);
        var carregada = await repositorio.ObterPorIdAsync(nota.Id);
        Assert.IsNotNull(carregada);

        // Agir
        repositorio.Remover(carregada);
        await new UnidadeDeTrabalho(contexto).SalvarAlteracoesAsync();

        // Verificar
        contexto.ChangeTracker.Clear();
        Assert.IsNull(await contexto.Notas.FindAsync(nota.Id));
        Assert.AreEqual(0, await contexto.NotaCategorias.CountAsync());
    }
}
