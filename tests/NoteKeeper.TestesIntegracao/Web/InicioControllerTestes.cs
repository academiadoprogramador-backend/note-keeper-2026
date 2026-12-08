using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using NoteKeeper.TestesIntegracao.Infraestrutura;

namespace NoteKeeper.TestesIntegracao.Web;

/// <summary>
/// Testa as páginas de erro, o 404 amigável e a preservação dos status HTTP.
/// </summary>
[TestClass]
public sealed class InicioControllerTestes
{
    private BancoTeste _banco = null!;
    private FabricaWebTestes _fabrica = null!;
    private HttpClient _cliente = null!;

    [TestInitialize]
    public async Task Inicializar()
    {
        _banco = await SqlServerTestesFixture.CriarBancoAsync();
        _fabrica = new FabricaWebTestes(_banco.ConnectionString);
        _cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [TestCleanup]
    public async Task Limpar()
    {
        _cliente.Dispose();
        _fabrica.Dispose();
        await _banco.DisposeAsync();
    }

    [TestMethod]
    public async Task ObterErro_DeveRetornar500ComPaginaGenerica()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/erro");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.InternalServerError, resposta.StatusCode);
        StringAssert.Contains(html, "Ocorreu um erro");
        StringAssert.Contains(html, "Não foi possível concluir a operação");
        Assert.IsFalse(html.Contains("stack trace", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(html.Contains("SqlException", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public async Task ObterErroComStatus404_DeveRetornarPaginaNaoEncontrada()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/erro/404");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
        StringAssert.Contains(html, "Página não encontrada");
        StringAssert.Contains(html, "Ir para notas");
    }

    [TestMethod]
    public async Task ObterRotaInexistente_DeveRetornar404Amigavel()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/rota-inexistente");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
        StringAssert.Contains(html, "Página não encontrada");
        StringAssert.Contains(html, "Navegação principal");
    }

    [TestMethod]
    public async Task ObterNotaInexistente_DeveRetornar404Amigavel()
    {
        // Agir
        using var resposta = await _cliente.GetAsync($"/notas/{Guid.NewGuid()}");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
        StringAssert.Contains(html, "Página não encontrada");
    }

    [TestMethod]
    public async Task ObterCategoriaInexistente_DeveRetornar404Amigavel()
    {
        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/categorias/{Guid.NewGuid()}/editar");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
        StringAssert.Contains(html, "Página não encontrada");
    }

    [TestMethod]
    public async Task ObterExclusaoDefinitivaDeNotaInexistente_DeveRetornar404Amigavel()
    {
        // Agir
        using var resposta = await _cliente.GetAsync(
            $"/lixeira/{Guid.NewGuid()}/excluir-definitivamente");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
        StringAssert.Contains(html, "Página não encontrada");
    }
}
