using Microsoft.EntityFrameworkCore;
using NoteKeeper.Infraestrutura.Persistencia;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Representa um banco de dados isolado criado para um teste de integração.
/// </summary>
internal sealed class BancoTeste : IAsyncDisposable
{
    public BancoTeste(
        NoteKeeperDbContext contexto,
        string connectionString,
        string nome)
    {
        Contexto = contexto;
        ConnectionString = connectionString;
        Nome = nome;
    }

    public NoteKeeperDbContext Contexto { get; }

    public string ConnectionString { get; }

    public string Nome { get; }

    /// <summary>
    /// Cria um novo contexto apontando para o mesmo banco de teste.
    /// </summary>
    public NoteKeeperDbContext CriarContexto()
    {
        var opcoes = new DbContextOptionsBuilder<NoteKeeperDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new NoteKeeperDbContext(opcoes);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await Contexto.Database.EnsureDeletedAsync();
        await Contexto.DisposeAsync();
    }
}
