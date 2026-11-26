using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoteKeeper.Dominio.Entidades;

namespace NoteKeeper.Infraestrutura.Persistencia.Configuracoes;

/// <summary>
/// Configura o mapeamento da entidade <see cref="Categoria"/>.
/// </summary>
public sealed class CategoriaConfiguracao : IEntityTypeConfiguration<Categoria>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");

        builder.HasKey(categoria => categoria.Id);
        builder.Property(categoria => categoria.Id).ValueGeneratedNever();

        builder.Property(categoria => categoria.Titulo)
            .HasMaxLength(Categoria.TamanhoMaximoTitulo)
            .IsRequired();

        builder.Property(categoria => categoria.TituloNormalizado)
            .HasMaxLength(Categoria.TamanhoMaximoTitulo)
            .IsRequired();

        builder.Property(categoria => categoria.CriadaEm).IsRequired();
        builder.Property(categoria => categoria.AtualizadaEm).IsRequired();

        builder.HasIndex(categoria => categoria.TituloNormalizado)
            .IsUnique()
            .HasDatabaseName("IX_Categorias_TituloNormalizado");

        builder.Navigation(categoria => categoria.Notas)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
