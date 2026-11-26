using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Infraestrutura.Persistencia.Conversores;

namespace NoteKeeper.Infraestrutura.Persistencia;

/// <summary>
/// Contexto de persistência da aplicação.
/// </summary>
public sealed class NoteKeeperDbContext : DbContext
{
    /// <summary>
    /// Cria o contexto com as opções configuradas.
    /// </summary>
    public NoteKeeperDbContext(DbContextOptions<NoteKeeperDbContext> options)
        : base(options)
    {
    }

    /// <summary>Notas cadastradas.</summary>
    public DbSet<Nota> Notas => Set<Nota>();

    /// <summary>Categorias cadastradas.</summary>
    public DbSet<Categoria> Categorias => Set<Categoria>();

    /// <summary>Vínculos entre notas e categorias.</summary>
    public DbSet<NotaCategoria> NotaCategorias => Set<NotaCategoria>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(NoteKeeperDbContext).Assembly);
    }

    /// <inheritdoc />
    protected override void ConfigureConventions(
        ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>()
            .HaveConversion<ConversorDataHoraUtc>();

        configurationBuilder.Properties<DateTime?>()
            .HaveConversion<ConversorDataHoraUtcAnulavel>();
    }
}
