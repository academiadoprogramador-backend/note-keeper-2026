namespace NoteKeeper.Dominio.Entidades;

/// <summary>
/// Representa o vínculo entre uma nota e uma categoria.
/// </summary>
public sealed class NotaCategoria
{
    // Construtor privado exigido pelo EF Core.
    private NotaCategoria()
    {
    }

    /// <summary>Identificador da nota.</summary>
    public Guid NotaId { get; private set; }

    /// <summary>Identificador da categoria.</summary>
    public Guid CategoriaId { get; private set; }
}
