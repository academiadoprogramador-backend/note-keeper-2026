using Microsoft.Extensions.Logging;

namespace NoteKeeper.Web.Infraestrutura;

/// <summary>
/// Registra erros inesperados com contexto da requisição e relança a exceção
/// para que o tratamento central renderize a página genérica de erro.
/// </summary>
public sealed class RegistradorExcecoesMiddleware
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<RegistradorExcecoesMiddleware> _logger;

    /// <summary>
    /// Cria o middleware de registro de exceções.
    /// </summary>
    public RegistradorExcecoesMiddleware(
        RequestDelegate proximo,
        ILogger<RegistradorExcecoesMiddleware> logger)
    {
        _proximo = proximo;
        _logger = logger;
    }

    /// <summary>
    /// Executa o próximo middleware e registra qualquer exceção não tratada.
    /// </summary>
    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (Exception excecao)
        {
            _logger.LogError(
                excecao,
                "Erro inesperado ao processar {Metodo} {Caminho}.",
                contexto.Request.Method,
                contexto.Request.Path);

            throw;
        }
    }
}
