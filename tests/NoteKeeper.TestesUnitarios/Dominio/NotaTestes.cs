using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Dominio.Excecoes;

namespace NoteKeeper.TestesUnitarios.Dominio;

/// <summary>
/// Testa as invariantes e transições de estado da entidade <see cref="Nota"/>.
/// </summary>
[TestClass]
public sealed class NotaTestes
{
    private static readonly DateTime AgoraUtc =
        new(2026, 11, 26, 12, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public void Criar_ComDadosValidos_DeveDefinirPropriedades()
    {
        // Agir
        var nota = Nota.Criar(
            "Revisar proposta",
            "Conferir escopo.",
            PrioridadeNota.Alta,
            AgoraUtc);

        // Verificar
        Assert.AreNotEqual(Guid.Empty, nota.Id);
        Assert.AreEqual("Revisar proposta", nota.Titulo);
        Assert.AreEqual("Conferir escopo.", nota.Descricao);
        Assert.AreEqual(PrioridadeNota.Alta, nota.Prioridade);
        Assert.AreEqual(AgoraUtc, nota.CriadaEm);
        Assert.AreEqual(AgoraUtc, nota.AtualizadaEm);
        Assert.IsNull(nota.ExcluidaEm);
        Assert.IsFalse(nota.EstaNaLixeira);
        Assert.AreEqual(0, nota.Categorias.Count);
    }

    [TestMethod]
    public void Criar_ComTituloVazio_DeveLancarExcecao()
    {
        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            Nota.Criar("   ", null, PrioridadeNota.Baixa, AgoraUtc));
    }

    [TestMethod]
    public void Criar_ComTituloAcimaDe120Caracteres_DeveLancarExcecao()
    {
        // Organizar
        var titulo = new string('a', Nota.TamanhoMaximoTitulo + 1);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            Nota.Criar(titulo, null, PrioridadeNota.Baixa, AgoraUtc));
    }

    [TestMethod]
    public void Criar_ComTituloComEspacos_DeveArmazenarTituloAparado()
    {
        // Agir
        var nota = Nota.Criar(
            "  Revisar   proposta  ",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);

        // Verificar
        Assert.AreEqual("Revisar   proposta", nota.Titulo);
    }

    [TestMethod]
    public void Criar_ComDescricaoVazia_DeveArmazenarNulo()
    {
        // Agir
        var nota = Nota.Criar(
            "Revisar proposta",
            "   ",
            PrioridadeNota.Baixa,
            AgoraUtc);

        // Verificar
        Assert.IsNull(nota.Descricao);
    }

    [TestMethod]
    public void Criar_ComDescricaoAcimaDe2000Caracteres_DeveLancarExcecao()
    {
        // Organizar
        var descricao = new string('a', Nota.TamanhoMaximoDescricao + 1);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            Nota.Criar("Revisar proposta", descricao, PrioridadeNota.Baixa, AgoraUtc));
    }

    [TestMethod]
    public void Criar_ComPrioridadeInvalida_DeveLancarExcecao()
    {
        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            Nota.Criar("Revisar proposta", null, (PrioridadeNota)0, AgoraUtc));
    }

    [TestMethod]
    public void Criar_ComDataSemUtc_DeveLancarExcecao()
    {
        // Organizar
        var dataSemUtc = DateTime.SpecifyKind(AgoraUtc, DateTimeKind.Unspecified);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            Nota.Criar("Revisar proposta", null, PrioridadeNota.Baixa, dataSemUtc));
    }

    [TestMethod]
    public void Atualizar_ComDadosValidos_DeveAtualizarAtualizadaEmEManterCriadaEm()
    {
        // Organizar
        var nota = Nota.Criar(
            "Revisar proposta",
            "Descrição antiga",
            PrioridadeNota.Baixa,
            AgoraUtc);
        var depois = AgoraUtc.AddHours(1);

        // Agir
        nota.Atualizar(
            "Revisar proposta final",
            "Descrição nova",
            PrioridadeNota.Alta,
            depois);

        // Verificar
        Assert.AreEqual("Revisar proposta final", nota.Titulo);
        Assert.AreEqual("Descrição nova", nota.Descricao);
        Assert.AreEqual(PrioridadeNota.Alta, nota.Prioridade);
        Assert.AreEqual(AgoraUtc, nota.CriadaEm);
        Assert.AreEqual(depois, nota.AtualizadaEm);
    }

    [TestMethod]
    public void Atualizar_NotaNaLixeira_DeveLancarExcecao()
    {
        // Organizar
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);
        nota.MoverParaLixeira(AgoraUtc);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            nota.Atualizar(
                "Outro título",
                null,
                PrioridadeNota.Alta,
                AgoraUtc.AddHours(1)));
    }

    [TestMethod]
    public void MoverParaLixeira_NotaAtiva_DevePreencherExcluidaEm()
    {
        // Organizar
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);
        var exclusao = AgoraUtc.AddHours(2);

        // Agir
        nota.MoverParaLixeira(exclusao);

        // Verificar
        Assert.AreEqual(exclusao, nota.ExcluidaEm);
        Assert.AreEqual(exclusao, nota.AtualizadaEm);
        Assert.IsTrue(nota.EstaNaLixeira);
    }

    [TestMethod]
    public void MoverParaLixeira_NotaJaNaLixeira_DeveLancarExcecao()
    {
        // Organizar
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);
        nota.MoverParaLixeira(AgoraUtc);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            nota.MoverParaLixeira(AgoraUtc.AddHours(1)));
    }

    [TestMethod]
    public void Restaurar_NotaNaLixeira_DeveLimparExcluidaEmEAtualizarAtualizadaEm()
    {
        // Organizar
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);
        nota.MoverParaLixeira(AgoraUtc.AddHours(1));
        var restauracao = AgoraUtc.AddHours(2);

        // Agir
        nota.Restaurar(restauracao);

        // Verificar
        Assert.IsNull(nota.ExcluidaEm);
        Assert.AreEqual(restauracao, nota.AtualizadaEm);
        Assert.IsFalse(nota.EstaNaLixeira);
    }

    [TestMethod]
    public void Restaurar_NotaAtiva_DeveLancarExcecao()
    {
        // Organizar
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            nota.Restaurar(AgoraUtc.AddHours(1)));
    }

    [TestMethod]
    public void Restaurar_DevePreservarCategorias()
    {
        // Organizar
        var categoria = Categoria.Criar("Trabalho", AgoraUtc);
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);
        nota.AdicionarCategoria(categoria);
        nota.MoverParaLixeira(AgoraUtc.AddHours(1));

        // Agir
        nota.Restaurar(AgoraUtc.AddHours(2));

        // Verificar
        Assert.AreEqual(1, nota.Categorias.Count);
        Assert.AreSame(categoria, nota.Categorias.Single());
    }

    [TestMethod]
    public void AdicionarCategoria_ComCategoriaValida_DeveVincular()
    {
        // Organizar
        var categoria = Categoria.Criar("Trabalho", AgoraUtc);
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);

        // Agir
        nota.AdicionarCategoria(categoria);

        // Verificar
        Assert.AreEqual(1, nota.Categorias.Count);
        Assert.AreSame(categoria, nota.Categorias.Single());
    }

    [TestMethod]
    public void AdicionarCategoria_ComCategoriaDuplicada_DeveLancarExcecao()
    {
        // Organizar
        var categoria = Categoria.Criar("Trabalho", AgoraUtc);
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);
        nota.AdicionarCategoria(categoria);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            nota.AdicionarCategoria(categoria));
    }

    [TestMethod]
    public void AdicionarCategoria_NotaNaLixeira_DeveLancarExcecao()
    {
        // Organizar
        var categoria = Categoria.Criar("Trabalho", AgoraUtc);
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);
        nota.MoverParaLixeira(AgoraUtc);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            nota.AdicionarCategoria(categoria));
    }

    [TestMethod]
    public void DefinirCategorias_ComDuplicatas_DeveLancarExcecao()
    {
        // Organizar
        var categoria = Categoria.Criar("Trabalho", AgoraUtc);
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);

        // Agir e verificar
        Assert.ThrowsExactly<ExcecaoValidacaoDominio>(() =>
            nota.DefinirCategorias([categoria, categoria]));
    }

    [TestMethod]
    public void DefinirCategorias_ComColecaoVazia_DeveLimparCategorias()
    {
        // Organizar
        var categoria = Categoria.Criar("Trabalho", AgoraUtc);
        var nota = Nota.Criar(
            "Revisar proposta",
            null,
            PrioridadeNota.Baixa,
            AgoraUtc);
        nota.AdicionarCategoria(categoria);

        // Agir
        nota.DefinirCategorias([]);

        // Verificar
        Assert.AreEqual(0, nota.Categorias.Count);
    }
}
