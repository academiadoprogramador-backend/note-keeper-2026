using System.Net;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.TestesIntegracao.Infraestrutura;
using NoteKeeper.Web.Controllers;

namespace NoteKeeper.TestesIntegracao.Web;

/// <summary>
/// Testa overposting, antiforgery e preservação de dados nos formulários.
/// </summary>
[TestClass]
public sealed class FormulariosSegurancaTestes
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
    public async Task EditarNota_ComIdDivergenteNoCorpo_DeveAtualizarNotaDaRota()
    {
        // Organizar
        var notaDaRota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Nota da rota", PrioridadeNota.Baixa);
        var outraNota = await DadosTeste.AdicionarNotaAsync(
            _banco.Contexto, "Outra nota", PrioridadeNota.Media);
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            $"/notas/{notaDaRota.Id}/editar");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/notas/{notaDaRota.Id}/editar",
            CriarFormulario(
                ("Id", outraNota.Id.ToString()),
                ("Titulo", "Nota da rota atualizada"),
                ("Prioridade", "Alta"),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        var atualizada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(nota => nota.Id == notaDaRota.Id);
        var inalterada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(nota => nota.Id == outraNota.Id);

        Assert.AreEqual("Nota da rota atualizada", atualizada.Titulo);
        Assert.AreEqual(PrioridadeNota.Alta, atualizada.Prioridade);
        Assert.AreEqual("Outra nota", inalterada.Titulo);
        Assert.AreEqual(PrioridadeNota.Media, inalterada.Prioridade);
    }

    [TestMethod]
    public async Task CriarNota_ComCamposExtras_NaoDeveAplicarPropriedadesNaoPrevistas()
    {
        // Organizar
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            "/notas/nova");

        // Agir
        using var resposta = await _cliente.PostAsync(
            "/notas/nova",
            CriarFormulario(
                ("Titulo", "Nota com campos extras"),
                ("Prioridade", "Alta"),
                ("ExcluidaEm", DadosTeste.AgoraUtc.ToString("O")),
                ("ProprietarioId", Guid.NewGuid().ToString()),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        var criada = await contexto.Notas
            .AsNoTracking()
            .SingleAsync(nota => nota.Titulo == "Nota com campos extras");

        Assert.IsNull(criada.ExcluidaEm);
        Assert.AreEqual(PrioridadeNota.Alta, criada.Prioridade);
    }

    [TestMethod]
    public async Task EditarCategoria_ComIdDivergenteNoCorpo_DeveAtualizarCategoriaDaRota()
    {
        // Organizar
        var categoriaDaRota = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Trabalho");
        var outraCategoria = await DadosTeste.AdicionarCategoriaAsync(
            _banco.Contexto, "Estudos");
        var token = await AntiforgeryTestesHelper.ObterTokenAsync(
            _cliente,
            $"/categorias/{categoriaDaRota.Id}/editar");

        // Agir
        using var resposta = await _cliente.PostAsync(
            $"/categorias/{categoriaDaRota.Id}/editar",
            CriarFormulario(
                ("Id", outraCategoria.Id.ToString()),
                ("Titulo", "Trabalho remoto"),
                (AntiforgeryTestesHelper.NomeCampo, token)));

        // Verificar
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode);

        await using var contexto = _banco.CriarContexto();
        var atualizada = await contexto.Categorias
            .AsNoTracking()
            .SingleAsync(categoria => categoria.Id == categoriaDaRota.Id);
        var inalterada = await contexto.Categorias
            .AsNoTracking()
            .SingleAsync(categoria => categoria.Id == outraCategoria.Id);

        Assert.AreEqual("Trabalho remoto", atualizada.Titulo);
        Assert.AreEqual("Estudos", inalterada.Titulo);
    }

    [TestMethod]
    public void TodasAsActionsPost_DevemTerValidateAntiForgeryToken()
    {
        // Organizar
        var tipos = typeof(NotasController).Assembly
            .GetTypes()
            .Where(tipo => typeof(ControllerBase).IsAssignableFrom(tipo)
                && !tipo.IsAbstract)
            .ToArray();

        var actionsPost = tipos
            .SelectMany(tipo => tipo
                .GetMethods(
                    BindingFlags.Public
                    | BindingFlags.Instance
                    | BindingFlags.DeclaredOnly)
                .SelectMany(metodo => metodo
                    .GetCustomAttributes<HttpPostAttribute>()
                    .Select(_ => new { Tipo = tipo, Metodo = metodo })))
            .ToArray();

        // Verificar
        Assert.IsTrue(actionsPost.Length > 0);

        foreach (var action in actionsPost)
        {
            Assert.IsNotNull(
                action.Metodo.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>(),
                $"{action.Tipo.Name}.{action.Metodo.Name} deve usar [ValidateAntiForgeryToken].");
        }
    }

    private static FormUrlEncodedContent CriarFormulario(
        params (string Nome, string Valor)[] campos)
    {
        return new FormUrlEncodedContent(
            campos.Select(campo =>
                new KeyValuePair<string, string>(campo.Nome, campo.Valor)));
    }
}
