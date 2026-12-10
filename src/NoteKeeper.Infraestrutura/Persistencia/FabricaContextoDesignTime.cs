using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NoteKeeper.Infraestrutura.Persistencia;

/// <summary>
/// Cria o contexto em tempo de design para as ferramentas do EF Core.
/// Evita que o dotnet-ef execute a inicialização do projeto Web.
/// </summary>
public sealed class FabricaContextoDesignTime
    : IDesignTimeDbContextFactory<NoteKeeperDbContext>
{
    /// <inheritdoc />
    public NoteKeeperDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            // Fallback apenas para gerar o modelo. Para aplicar migrações, defina
            // ConnectionStrings__DefaultConnection ou exporte MSSQL_SA_PASSWORD do .env.
            var construtor = new SqlConnectionStringBuilder
            {
                DataSource = "localhost,1433",
                InitialCatalog = "NoteKeeper",
                UserID = "sa",
                Password = Environment.GetEnvironmentVariable("MSSQL_SA_PASSWORD")
                    ?? "__Defina_ConnectionStrings__DefaultConnection__",
                TrustServerCertificate = true
            };

            connectionString = construtor.ConnectionString;
        }

        // Também vale para o bundle de migração executado no deploy.
        var opcoes = new DbContextOptionsBuilder<NoteKeeperDbContext>()
            .UseSqlServer(
                connectionString,
                opcoesSqlServer => opcoesSqlServer.EnableRetryOnFailure(3))
            .Options;

        return new NoteKeeperDbContext(opcoes);
    }
}
