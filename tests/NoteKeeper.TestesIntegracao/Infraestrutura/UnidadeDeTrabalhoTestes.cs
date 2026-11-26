using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Dominio.Excecoes;
using NoteKeeper.Infraestrutura.Repositorios;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Testa a tradução de erros do banco e a fronteira transacional.
/// </summary>
[TestClass]
public sealed class UnidadeDeTrabalhoTestes
{
    [TestMethod]
    public async Task SalvarAlteracoesAsync_ComTituloNormalizadoDuplicado_DeveLancarExcecaoConflitoDominio()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        contexto.Categorias.Add(Categoria.Criar("Trabalho", DadosTeste.AgoraUtc));
        await contexto.SaveChangesAsync();

        contexto.Categorias.Add(Categoria.Criar("trabalho", DadosTeste.AgoraUtc));
        var unidadeDeTrabalho = new UnidadeDeTrabalho(contexto);

        // Agir e verificar
        var excecao = await Assert.ThrowsExactlyAsync<ExcecaoConflitoDominio>(
            () => unidadeDeTrabalho.SalvarAlteracoesAsync());

        StringAssert.Contains(excecao.Message, "categoria");
    }

    [TestMethod]
    public async Task SalvarAlteracoesAsync_AoRemoverCategoriaComNota_DeveLancarExcecaoConflitoDominio()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        var categoria = await DadosTeste.AdicionarCategoriaAsync(contexto, "Trabalho");
        await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota vinculada", PrioridadeNota.Baixa,
            DadosTeste.AgoraUtc, categoria);
        contexto.ChangeTracker.Clear();

        var categoriaCarregada = await contexto.Categorias.FindAsync(categoria.Id);
        Assert.IsNotNull(categoriaCarregada);
        contexto.Categorias.Remove(categoriaCarregada);

        var unidadeDeTrabalho = new UnidadeDeTrabalho(contexto);

        // Agir e verificar
        var excecao = await Assert.ThrowsExactlyAsync<ExcecaoConflitoDominio>(
            () => unidadeDeTrabalho.SalvarAlteracoesAsync());

        StringAssert.Contains(excecao.Message, "vínculos");
    }

    [TestMethod]
    public async Task SalvarAlteracoesAsync_ComAlteracoesValidas_DeveRetornarQuantidadeAfetada()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        contexto.Categorias.Add(Categoria.Criar("Trabalho", DadosTeste.AgoraUtc));
        var unidadeDeTrabalho = new UnidadeDeTrabalho(contexto);

        // Agir
        var quantidade = await unidadeDeTrabalho.SalvarAlteracoesAsync();

        // Verificar
        Assert.AreEqual(1, quantidade);
        Assert.AreEqual(1, await contexto.Categorias.CountAsync());
    }
}
