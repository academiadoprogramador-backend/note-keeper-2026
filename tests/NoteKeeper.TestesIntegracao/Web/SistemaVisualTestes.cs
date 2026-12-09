using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using NoteKeeper.TestesIntegracao.Infraestrutura;

namespace NoteKeeper.TestesIntegracao.Web;

/// <summary>
/// Testa o sistema visual Material Design 3: tokens, fontes locais,
/// iconografia, componentes e ausência de dependências de CDN.
/// </summary>
[TestClass]
public sealed class SistemaVisualTestes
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
    public async Task ObterNotas_DeveCarregarDesignSystemAntesDoSite()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/notas");
        var html = await resposta.Content.ReadAsStringAsync();

        var indiceDesign = html.IndexOf(
            "/css/design-system.css",
            StringComparison.Ordinal);
        var indiceSite = html.IndexOf("/css/site.css", StringComparison.Ordinal);

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(html, "/lib/roboto/roboto-latin.woff2");
        StringAssert.Contains(
            html,
            "/lib/material-symbols/material-symbols-outlined.woff2");
        Assert.IsTrue(indiceDesign >= 0, "O design system deve ser referenciado.");
        Assert.IsTrue(indiceSite > indiceDesign, "site.css deve vir depois dos tokens.");
        Assert.IsFalse(html.Contains("bootstrap-icons", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(html.Contains("cdn.jsdelivr.net", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(html.Contains("unpkg.com", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(html.Contains("cdnjs.cloudflare.com", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public async Task ObterCssDesignSystem_DeveConterTokensDosDoisTemas()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/css/design-system.css");
        var css = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(css, "font-family: \"Roboto\"");
        StringAssert.Contains(css, "Material Symbols Outlined");
        StringAssert.Contains(css, "../lib/roboto/roboto-latin.woff2");
        StringAssert.Contains(
            css,
            "../lib/material-symbols/material-symbols-outlined.woff2");
        StringAssert.Contains(css, "--md-sys-color-primary");
        StringAssert.Contains(css, "--md-sys-color-surface");
        StringAssert.Contains(css, "--md-sys-color-outline");
        StringAssert.Contains(css, "--md-sys-color-priority-high-container");
        StringAssert.Contains(css, "--md-sys-typescale-headline-small-size");
        StringAssert.Contains(css, "--md-sys-shape-corner-medium");
        StringAssert.Contains(css, "--md-sys-elevation-level1");
        StringAssert.Contains(css, "--md-sys-state-hover-state-layer-opacity");
        StringAssert.Contains(css, "--md-sys-motion-duration-short4");
        StringAssert.Contains(css, "--md-sys-motion-easing-standard");
        StringAssert.Contains(css, "[data-bs-theme=\"dark\"]");
        StringAssert.Contains(css, "@media (prefers-color-scheme: dark)");
        StringAssert.Contains(css, ":root:not([data-bs-theme])");
        Assert.IsFalse(css.Contains("https://", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public async Task AssetsDeFontesLocais_DevemSerServidos()
    {
        // Agir
        using var roboto = await _cliente.GetAsync("/lib/roboto/roboto-latin.woff2");
        using var robotoExt = await _cliente.GetAsync(
            "/lib/roboto/roboto-latin-ext.woff2");
        using var symbols = await _cliente.GetAsync(
            "/lib/material-symbols/material-symbols-outlined.woff2");

        var bytesRoboto = await roboto.Content.ReadAsByteArrayAsync();
        var bytesRobotoExt = await robotoExt.Content.ReadAsByteArrayAsync();
        var bytesSymbols = await symbols.Content.ReadAsByteArrayAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, roboto.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, robotoExt.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, symbols.StatusCode);
        Assert.IsTrue(bytesRoboto.Length > 1_000);
        Assert.IsTrue(bytesRobotoExt.Length > 1_000);
        Assert.IsTrue(bytesSymbols.Length > 1_000);
    }

    [TestMethod]
    public async Task Views_DevemUsarMaterialSymbolsSemBootstrapIcons()
    {
        var rotas = new[]
        {
            "/notas",
            "/notas/nova",
            "/categorias",
            "/categorias/nova",
            "/lixeira"
        };

        foreach (var rota in rotas)
        {
            // Agir
            using var resposta = await _cliente.GetAsync(rota);
            var html = await resposta.Content.ReadAsStringAsync();

            // Verificar
            Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode, rota);
            StringAssert.Contains(html, "material-symbols-outlined", rota);
            Assert.IsFalse(
                html.Contains("bi bi-", StringComparison.Ordinal),
                $"A rota {rota} ainda usa Bootstrap Icons.");
            Assert.IsFalse(
                html.Contains("bootstrap-icons", StringComparison.OrdinalIgnoreCase),
                $"A rota {rota} ainda referencia Bootstrap Icons.");
        }
    }

    [TestMethod]
    public async Task ObterCssDeComponentes_DeveConterPadroesMaterial3()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/css/site.css");
        var css = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(css, ".app-barra-superior");
        StringAssert.Contains(css, ".menu-lateral__link.active");
        StringAssert.Contains(css, ".menu-lateral__categoria");
        StringAssert.Contains(css, ".menu-lateral__prioridade");
        StringAssert.Contains(css, "var(--md-sys-color-secondary-container)");
        StringAssert.Contains(css, ".nota-card");
        StringAssert.Contains(css, "border-radius: var(--md-sys-shape-corner-medium)");
        StringAssert.Contains(css, ".app-botao-icone");
        StringAssert.Contains(css, ".form-control");
        StringAssert.Contains(css, ".tabela-categorias");
        StringAssert.Contains(css, ".estado-vazio");
        StringAssert.Contains(css, "@media (hover: hover)");
        StringAssert.Contains(css, "prefers-reduced-motion: reduce");
        Assert.IsFalse(css.Contains("bootstrap-icons", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(css.Contains("bi bi-", StringComparison.Ordinal));
    }

    [TestMethod]
    public async Task JsDeTema_DeveTrocarSimbolosMaterial()
    {
        // Agir
        using var resposta = await _cliente.GetAsync("/js/site.js");
        var js = await resposta.Content.ReadAsStringAsync();

        // Verificar
        Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);
        StringAssert.Contains(js, "alternar-tema");
        StringAssert.Contains(js, "light_mode");
        StringAssert.Contains(js, "dark_mode");
        StringAssert.Contains(js, "material-symbols-outlined");
        Assert.IsFalse(js.Contains("bi-sun", StringComparison.Ordinal));
        Assert.IsFalse(js.Contains("bi-moon-stars", StringComparison.Ordinal));
    }
}
