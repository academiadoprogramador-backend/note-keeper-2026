using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Infraestrutura.Persistencia;
using Testcontainers.MsSql;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Compartilha um container SQL Server entre os testes e cria bancos isolados.
/// </summary>
[TestClass]
public sealed class SqlServerTestesFixture
{
    private const string Imagem = "mcr.microsoft.com/mssql/server:2022-latest";
    private static readonly string Senha = $"SenhaForte!{Guid.NewGuid():N}";

    private static readonly Lazy<Task<MsSqlContainer>> Container =
        new(IniciarContainerAsync);

    /// <summary>
    /// Cria um banco limpo, aplica as migrações e devolve o contexto inicial.
    /// </summary>
    internal static async Task<BancoTeste> CriarBancoAsync()
    {
        var container = await Container.Value;
        var nomeBanco = $"NoteKeeperTestes_{Guid.NewGuid():N}";

        await using (var conexao = new SqlConnection(container.GetConnectionString()))
        {
            await conexao.OpenAsync();

            await using var comando = conexao.CreateCommand();
            comando.CommandText = $"CREATE DATABASE [{nomeBanco}]";
            await comando.ExecuteNonQueryAsync();
        }

        var connectionString = new SqlConnectionStringBuilder(
            container.GetConnectionString())
        {
            InitialCatalog = nomeBanco
        }.ConnectionString;

        var opcoes = new DbContextOptionsBuilder<NoteKeeperDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        var contexto = new NoteKeeperDbContext(opcoes);
        await contexto.Database.MigrateAsync();

        return new BancoTeste(contexto, connectionString, nomeBanco);
    }

    private static async Task<MsSqlContainer> IniciarContainerAsync()
    {
        var container = new MsSqlBuilder(Imagem)
            .WithPassword(Senha)
            .Build();

        await container.StartAsync();
        return container;
    }

    [AssemblyCleanup]
    public static void EncerrarContainer()
    {
        if (!Container.IsValueCreated)
        {
            return;
        }

        try
        {
            var container = Container.Value.GetAwaiter().GetResult();
            container.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
        catch
        {
            // A limpeza não deve mascarar o resultado dos testes.
        }
    }
}
