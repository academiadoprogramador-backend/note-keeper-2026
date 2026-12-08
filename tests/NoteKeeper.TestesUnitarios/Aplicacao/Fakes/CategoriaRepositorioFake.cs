using NoteKeeper.Aplicacao.Categorias;
using NoteKeeper.Dominio.Entidades;

namespace NoteKeeper.TestesUnitarios.Aplicacao.Fakes;

/// <summary>
/// Repositório de categorias em memória para os testes de aplicação.
/// </summary>
internal sealed class CategoriaRepositorioFake : ICategoriaRepositorio
{
    /// <summary>Categorias disponíveis no repositório.</summary>
    public List<Categoria> Categorias { get; } = [];

    /// <summary>Quantidade de notas vinculadas por categoria, incluindo a lixeira.</summary>
    public Dictionary<Guid, int> NotasPorCategoria { get; } = [];

    /// <summary>Quantidade de notas ativas por categoria.</summary>
    public Dictionary<Guid, int> NotasAtivasPorCategoria { get; } = [];

    /// <summary>Identificadores consultados por <see cref="ObterPorIdsAsync"/>.</summary>
    public List<Guid> IdsConsultados { get; } = [];

    /// <summary>Categorias adicionadas pelo serviço.</summary>
    public List<Categoria> Adicionadas { get; } = [];

    /// <summary>Categorias removidas pelo serviço.</summary>
    public List<Categoria> Removidas { get; } = [];

    /// <inheritdoc />
    public Task<IReadOnlyList<Categoria>> ObterTodasAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Categoria> categorias = Categorias
            .OrderBy(categoria => categoria.Titulo)
            .ToArray();

        return Task.FromResult(categorias);
    }

    /// <inheritdoc />
    public Task<Categoria?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default,
        bool rastrear = true)
    {
        return Task.FromResult(
            Categorias.FirstOrDefault(categoria => categoria.Id == id));
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<Categoria>> ObterPorIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        var identificadores = ids.ToArray();
        IdsConsultados.AddRange(identificadores);

        IReadOnlyList<Categoria> categorias = Categorias
            .Where(categoria => identificadores.Contains(categoria.Id))
            .ToArray();

        return Task.FromResult(categorias);
    }

    /// <inheritdoc />
    public Task<bool> ExisteTituloAsync(
        string titulo,
        Guid? ignorarId = null,
        CancellationToken cancellationToken = default)
    {
        var tituloNormalizado = Categoria.NormalizarTituloParaComparacao(titulo);

        return Task.FromResult(Categorias.Any(categoria =>
            categoria.TituloNormalizado == tituloNormalizado
            && (ignorarId is null || categoria.Id != ignorarId)));
    }

    /// <inheritdoc />
    public Task<int> ContarNotasVinculadasAsync(
        Guid categoriaId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            NotasPorCategoria.GetValueOrDefault(categoriaId));
    }

    /// <inheritdoc />
    public Task<IReadOnlyDictionary<Guid, int>> ObterQuantidadesNotasAtivasAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyDictionary<Guid, int> contagens =
            new Dictionary<Guid, int>(NotasAtivasPorCategoria);

        return Task.FromResult(contagens);
    }

    /// <inheritdoc />
    public void Adicionar(Categoria categoria)
    {
        Categorias.Add(categoria);
        Adicionadas.Add(categoria);
    }

    /// <inheritdoc />
    public void Remover(Categoria categoria)
    {
        Categorias.Remove(categoria);
        Removidas.Add(categoria);
    }
}
