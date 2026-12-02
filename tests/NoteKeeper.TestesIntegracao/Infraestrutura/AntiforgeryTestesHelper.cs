using System.Net;
using System.Text.RegularExpressions;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Extrai o token antiforgery dos formulários renderizados nos testes.
/// </summary>
internal static partial class AntiforgeryTestesHelper
{
    /// <summary>Nome do campo oculto gerado pelo ASP.NET Core.</summary>
    public const string NomeCampo = "__RequestVerificationToken";

    private static readonly Regex CampoToken = new(
        $"name=\"{NomeCampo}\"[^>]*value=\"([^\"]+)\"",
        RegexOptions.Compiled);

    /// <summary>
    /// Extrai o token antiforgery do HTML informado.
    /// </summary>
    public static string ExtrairToken(string html)
    {
        var correspondencia = CampoToken.Match(html);

        if (!correspondencia.Success)
        {
            throw new InvalidOperationException(
                "O HTML informado não contém um token antiforgery.");
        }

        return WebUtility.HtmlDecode(correspondencia.Groups[1].Value);
    }

    /// <summary>
    /// Obtém o HTML de uma página e extrai o token antiforgery do formulário.
    /// </summary>
    public static async Task<string> ObterTokenAsync(
        HttpClient cliente,
        string url)
    {
        var html = await cliente.GetStringAsync(url);

        return ExtrairToken(html);
    }
}
