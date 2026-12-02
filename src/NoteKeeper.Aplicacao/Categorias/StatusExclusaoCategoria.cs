namespace NoteKeeper.Aplicacao.Categorias;

/// <summary>
/// Indica o desfecho da tentativa de excluir uma categoria.
/// </summary>
public enum StatusExclusaoCategoria
{
    /// <summary>A categoria foi excluída.</summary>
    Excluida = 1,

    /// <summary>A categoria não existe.</summary>
    NaoEncontrada = 2,

    /// <summary>A categoria possui notas vinculadas e não pode ser excluída.</summary>
    PossuiNotas = 3
}
