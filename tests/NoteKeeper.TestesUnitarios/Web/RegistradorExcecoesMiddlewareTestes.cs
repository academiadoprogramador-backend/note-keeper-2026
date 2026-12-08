using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using NoteKeeper.Web.Infraestrutura;

namespace NoteKeeper.TestesUnitarios.Web;

/// <summary>
/// Testa o registro estruturado de erros inesperados.
/// </summary>
[TestClass]
public sealed class RegistradorExcecoesMiddlewareTestes
{
    [TestMethod]
    public async Task InvokeAsync_ComExcecao_DeveRegistrarMetodoCaminhoERelancar()
    {
        // Organizar
        var logger = new LoggerFake<RegistradorExcecoesMiddleware>();
        var excecao = new InvalidOperationException("falha inesperada");
        var middleware = new RegistradorExcecoesMiddleware(
            _ => throw excecao,
            logger);
        var contexto = new DefaultHttpContext();
        contexto.Request.Method = HttpMethods.Post;
        contexto.Request.Path = "/notas";

        // Agir
        var capturada = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => middleware.InvokeAsync(contexto));

        // Verificar
        Assert.AreSame(excecao, capturada);
        Assert.AreEqual(1, logger.Registros.Count);
        var registro = logger.Registros[0];
        Assert.AreEqual(LogLevel.Error, registro.Nivel);
        StringAssert.Contains(registro.Mensagem, "POST");
        StringAssert.Contains(registro.Mensagem, "/notas");
        Assert.AreSame(excecao, registro.Excecao);
    }

    [TestMethod]
    public async Task InvokeAsync_SemExcecao_NaoDeveRegistrarErro()
    {
        // Organizar
        var logger = new LoggerFake<RegistradorExcecoesMiddleware>();
        var middleware = new RegistradorExcecoesMiddleware(
            _ => Task.CompletedTask,
            logger);
        var contexto = new DefaultHttpContext();

        // Agir
        await middleware.InvokeAsync(contexto);

        // Verificar
        Assert.AreEqual(0, logger.Registros.Count);
    }

    private sealed class LoggerFake<T> : ILogger<T>
    {
        public List<Registro> Registros { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Registros.Add(new Registro(
                logLevel,
                formatter(state, exception),
                exception));
        }
    }

    private sealed record Registro(
        LogLevel Nivel,
        string Mensagem,
        Exception? Excecao);
}
