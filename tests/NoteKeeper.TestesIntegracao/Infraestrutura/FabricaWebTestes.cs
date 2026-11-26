using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Cria a aplicação Web no ambiente de testes, sem executar migração ou seed.
/// </summary>
public sealed class FabricaWebTestes : WebApplicationFactory<Program>
{
    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuracao) =>
        {
            configuracao.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    "Server=localhost,1433;Database=NoteKeeperTestes;Trusted_Connection=True;TrustServerCertificate=True"
            });
        });
    }
}
