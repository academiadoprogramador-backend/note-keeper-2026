using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.TestesIntegracao.Infraestrutura;

namespace NoteKeeper.TestesIntegracao.Web;

/// <summary>
/// Testa a alternância de tema claro/escuro, a inicialização sem flash,
/// a acessibilidade do controle e as variáveis de tema dos assets.
/// </summary>
[TestClass]
public sealed class TemaClaroEscuroTestes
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
    public async Task ObterNotas_DeveAplicarTemaAntesDoConteudo()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);

        var indiceScript = html.IndexOf("notekeeper-tema", StringComparison.Ordinal);
        var indiceConteudo = html.IndexOf("<body", StringComparison.OrdinalIgnoreCase);
        var indiceEstilo = html.IndexOf("bootstrap.min.css", StringComparison.Ordinal);

        Assert.IsTrue(indiceScript >= 0, "O script de tema deve estar presente.");
        Assert.IsTrue(
            indiceScript < indiceConteudo,
            "O script de tema deve vir antes do conteúdo.");
        Assert.IsTrue(
            indiceScript < indiceEstilo,
            "O script de tema deve vir antes dos estilos.");
        StringAssert.Contains(html, "prefers-color-scheme: dark");
        StringAssert.Contains(html, "data-bs-theme");
        StringAssert.Contains(html, "localStorage");
    }

    [TestMethod]
    public async Task ObterNotas_DeveRenderizarControleDeTemaAcessivel()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "id=\"alternar-tema\"");
        StringAssert.Contains(html, "hidden");
        StringAssert.Contains(html, "aria-label=\"Ativar tema escuro\"");
        StringAssert.Contains(html, "aria-pressed=\"false\"");
        StringAssert.Contains(html, "material-symbols-outlined");
        StringAssert.Contains(html, ">dark_mode</span>");
        StringAssert.Contains(html, "aria-hidden=\"true\"");
    }

    [TestMethod]
    public async Task ObterNotas_NaoDeveUsarClassesFixasDoTemaClaro()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        Assert.IsFalse(html.Contains("navbar-light"));
        Assert.IsFalse(html.Contains("bg-white"));
        Assert.IsFalse(html.Contains("bg-light"));
    }

    [TestMethod]
    public async Task ObterCssPrincipal_DeveConterVariaveisDeTema()
    {
        // Agir
        using var respostaDesign = await _cliente.GetAsync("/css/design-system.css");
        var design = await respostaDesign.Content.ReadAsStringAsync();
        using var respostaSite = await _cliente.GetAsync("/css/site.css");
        var site = await respostaSite.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, respostaDesign.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, respostaSite.StatusCode);
        StringAssert.Contains(design, "--md-sys-color-primary");
        StringAssert.Contains(design, "--md-sys-color-surface");
        StringAssert.Contains(design, "--md-sys-color-on-surface");
        StringAssert.Contains(design, "--md-sys-typescale-font-family");
        StringAssert.Contains(design, "[data-bs-theme=\"dark\"]");
        StringAssert.Contains(design, "@media (prefers-color-scheme: dark)");
        StringAssert.Contains(design, ":root:not([data-bs-theme])");
        StringAssert.Contains(design, "--md-sys-elevation-level1");
        StringAssert.Contains(design, "--md-sys-shape-corner-medium");
        StringAssert.Contains(design, "--bs-primary: var(--md-sys-color-primary)");
        StringAssert.Contains(site, "var(--bs-link-color)");
        StringAssert.Contains(site, "var(--md-sys-color-primary)");
        StringAssert.Contains(site, "prefers-reduced-motion: reduce");
        Assert.IsFalse(design.Contains("https://", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(design.Contains("#0077cc"));
        Assert.IsFalse(design.Contains("#1b6ec2"));
        Assert.IsFalse(design.Contains("#e5e5e5"));
        Assert.IsFalse(design.Contains("#258cfb"));
    }

    [TestMethod]
    public async Task ObterJsPrincipal_DeveConterAlternanciaEPersistencia()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/js/site.js");
        var js = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(js, "alternar-tema");
        StringAssert.Contains(js, "light_mode");
        StringAssert.Contains(js, "dark_mode");
        StringAssert.Contains(js, "aria-pressed");
        StringAssert.Contains(js, "notekeeperTema.definir");
        StringAssert.Contains(js, "prefers-color-scheme: dark");
    }

    [TestMethod]
    public async Task ObterNotas_ComPrioridades_DeveManterRotulosEClasses()
    {
        // Organizar
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota baixa", PrioridadeNota.Baixa);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota media", PrioridadeNota.Media);
        await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota alta", PrioridadeNota.Alta);

        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await resposta.Content.ReadAsStringAsync();
        var texto = WebUtility.HtmlDecode(html);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "nota-prioridade-baixa");
        StringAssert.Contains(html, "nota-prioridade-media");
        StringAssert.Contains(html, "nota-prioridade-alta");
        StringAssert.Contains(texto, "Baixa");
        StringAssert.Contains(texto, "Média");
        StringAssert.Contains(texto, "Alta");
    }
}
