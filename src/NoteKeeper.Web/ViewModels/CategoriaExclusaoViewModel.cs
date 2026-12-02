namespace NoteKeeper.Web.ViewModels;

/// <summary>
/// Representa a confirmação de exclusão de uma categoria.
/// </summary>
public sealed class CategoriaExclusaoViewModel
{
    /// <summary>Identificador da categoria.</summary>
    public Guid Id { get; init; }

    /// <summary>Título da categoria.</summary>
    public string Titulo { get; init; } = string.Empty;

    /// <summary>Quantidade de notas vinculadas, incluindo as da lixeira.</summary>
    public int QuantidadeNotas { get; init; }

    /// <summary>Indica se a categoria pode ser excluída.</summary>
    public bool PodeExcluir => QuantidadeNotas == 0;
}
