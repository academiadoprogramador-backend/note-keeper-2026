namespace NoteKeeper.Aplicacao.Categorias;

/// <summary>
/// Representa os dados de uma categoria para a confirmação de exclusão.
/// </summary>
/// <param name="Id">Identificador da categoria.</param>
/// <param name="Titulo">Título normalizado da categoria.</param>
/// <param name="QuantidadeNotas">
/// Quantidade de notas vinculadas, incluindo as que estão na lixeira.
/// </param>
public sealed record CategoriaExclusaoDto(
    Guid Id,
    string Titulo,
    int QuantidadeNotas)
{
    /// <summary>Indica se a categoria pode ser excluída.</summary>
    public bool PodeExcluir => QuantidadeNotas == 0;
}
