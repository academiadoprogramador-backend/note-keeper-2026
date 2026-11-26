using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoteKeeper.Dominio.Entidades;

namespace NoteKeeper.Infraestrutura.Persistencia.Configuracoes;

/// <summary>
/// Configura o mapeamento da entidade <see cref="Nota"/>.
/// </summary>
public sealed class NotaConfiguracao : IEntityTypeConfiguration<Nota>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Nota> builder)
    {
        builder.ToTable("Notas");

        builder.HasKey(nota => nota.Id);
        builder.Property(nota => nota.Id).ValueGeneratedNever();

        builder.Property(nota => nota.Titulo)
            .HasMaxLength(Nota.TamanhoMaximoTitulo)
            .IsRequired();

        builder.Property(nota => nota.Descricao)
            .HasMaxLength(Nota.TamanhoMaximoDescricao);

        builder.Property(nota => nota.Prioridade)
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(nota => nota.CriadaEm).IsRequired();
        builder.Property(nota => nota.AtualizadaEm).IsRequired();
        builder.Property(nota => nota.ExcluidaEm);

        builder.Ignore(nota => nota.EstaNaLixeira);

        builder.HasIndex(nota => nota.ExcluidaEm)
            .HasDatabaseName("IX_Notas_ExcluidaEm");

        builder.HasIndex(nota => nota.Prioridade)
            .HasDatabaseName("IX_Notas_Prioridade");

        builder.Navigation(nota => nota.Categorias)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(nota => nota.Categorias)
            .WithMany(categoria => categoria.Notas)
            .UsingEntity<NotaCategoria>(
                juncao => juncao
                    .HasOne<Categoria>()
                    .WithMany()
                    .HasForeignKey(notaCategoria => notaCategoria.CategoriaId)
                    .OnDelete(DeleteBehavior.Restrict),
                juncao => juncao
                    .HasOne<Nota>()
                    .WithMany()
                    .HasForeignKey(notaCategoria => notaCategoria.NotaId)
                    .OnDelete(DeleteBehavior.Cascade));
    }
}
