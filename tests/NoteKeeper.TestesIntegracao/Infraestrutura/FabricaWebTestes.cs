using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NoteKeeper.Infraestrutura.Persistencia;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Cria a aplicação Web no ambiente de testes, sem executar migração ou seed.
/// </summary>
public sealed class FabricaWebTestes : WebApplicationFactory<Program>
{
    private readonly string _connectionString;
    private readonly string _fusoHorario;

    /// <summary>
    /// Cria a fábrica com uma connection string fictícia, usada por testes que
    /// não acessam o banco.
    /// </summary>
    public FabricaWebTestes()
        : this(
            "Server=localhost,1433;Database=NoteKeeperTestes;" +
            "Trusted_Connection=True;TrustServerCertificate=True")
    {
    }

    /// <summary>
    /// Cria a fábrica apontando para o banco de testes informado.
    /// </summary>
    public FabricaWebTestes(string connectionString)
        : this(connectionString, "UTC")
    {
    }

    /// <summary>
    /// Cria a fábrica apontando para o banco e o fuso horário informados.
    /// </summary>
    public FabricaWebTestes(string connectionString, string fusoHorario)
    {
        _connectionString = connectionString;
        _fusoHorario = fusoHorario;
    }

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuracao) =>
        {
            configuracao.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = _connectionString,
                ["FusoHorario"] = _fusoHorario
            });
        });

        // Substitui o contexto registrado pela aplicação pelo banco isolado do teste.
        builder.ConfigureServices(servicos =>
        {
            servicos.RemoveAll<DbContextOptions<NoteKeeperDbContext>>();
            servicos.RemoveAll<NoteKeeperDbContext>();
            servicos.RemoveAll<IDbContextOptionsConfiguration<NoteKeeperDbContext>>();

            servicos.AddDbContext<NoteKeeperDbContext>(opcoes =>
                opcoes.UseSqlServer(_connectionString));
        });
    }
}
