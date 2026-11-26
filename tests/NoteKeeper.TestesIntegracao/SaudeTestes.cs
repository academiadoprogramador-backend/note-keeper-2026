using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace NoteKeeper.TestesIntegracao;

/// <summary>
/// Verifica que a aplicação inicia e responde nas rotas técnicas da fundação.
/// </summary>
[TestClass]
public sealed class SaudeTestes
{
    [TestMethod]
    public async Task ObterSaude_ComAplicacaoIniciada_DeveRetornarStatus200()
    {
        // Organizar
        using var fabrica = new WebApplicationFactory<Program>();
        using var cliente = fabrica.CreateClient();

        // Agir
        using var resposta = await cliente.GetAsync("/saude");

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
    }

    [TestMethod]
    public async Task ObterRaiz_ComAplicacaoIniciada_DeveRetornarStatus200()
    {
        // Organizar
        using var fabrica = new WebApplicationFactory<Program>();
        using var cliente = fabrica.CreateClient();

        // Agir
        using var resposta = await cliente.GetAsync("/");

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
    }
}
