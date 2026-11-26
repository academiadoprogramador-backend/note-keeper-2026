using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoteKeeper.Dominio.Entidades;

namespace NoteKeeper.Infraestrutura.Persistencia.Configuracoes;

/// <summary>
/// Configura o mapeamento da entidade de junção <see cref="NotaCategoria"/>.
/// </summary>
public sealed class NotaCategoriaConfiguracao
    : IEntityTypeConfiguration<NotaCategoria>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<NotaCategoria> builder)
    {
        builder.ToTable("NotaCategoria");

        // As relações e as ações de exclusão são configuradas em NotaConfiguracao,
        // dentro de UsingEntity, para preservar as navegações de coleção do domínio.
        builder.HasKey(notaCategoria => new
        {
            notaCategoria.NotaId,
            notaCategoria.CategoriaId
        });

        builder.HasIndex(notaCategoria => notaCategoria.CategoriaId)
            .HasDatabaseName("IX_NotaCategoria_CategoriaId");
    }
}
