using Microsoft.EntityFrameworkCore;
using NoteKeeper.Aplicacao.Categorias;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Infraestrutura.Persistencia;

namespace NoteKeeper.Infraestrutura.Repositorios;

/// <summary>
/// Implementa a persistência de categorias com EF Core.
/// </summary>
public sealed class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly NoteKeeperDbContext _contexto;

    /// <summary>
    /// Cria o repositório de categorias.
    /// </summary>
    public CategoriaRepositorio(NoteKeeperDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Categoria>> ObterTodasAsync(
        CancellationToken cancellationToken = default)
    {
        return await _contexto.Categorias
            .AsNoTracking()
            .OrderBy(categoria => categoria.Titulo)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<Categoria?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default,
        bool rastrear = true)
    {
        var consulta = _contexto.Categorias.AsQueryable();

        if (!rastrear)
        {
            consulta = consulta.AsNoTracking();
        }

        return consulta.FirstOrDefaultAsync(
            categoria => categoria.Id == id,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Categoria>> ObterPorIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        var identificadores = ids.Distinct().ToArray();

        return await _contexto.Categorias
            .Where(categoria => identificadores.Contains(categoria.Id))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExisteTituloAsync(
        string titulo,
        Guid? ignorarId = null,
        CancellationToken cancellationToken = default)
    {
        var tituloNormalizado = Categoria.NormalizarTituloParaComparacao(titulo);

        return _contexto.Categorias.AnyAsync(
            categoria => categoria.TituloNormalizado == tituloNormalizado
                && (ignorarId == null || categoria.Id != ignorarId),
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> ContarNotasVinculadasAsync(
        Guid categoriaId,
        CancellationToken cancellationToken = default)
    {
        return _contexto.NotaCategorias
            .CountAsync(
                notaCategoria => notaCategoria.CategoriaId == categoriaId,
                cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<Guid, int>> ObterQuantidadesNotasAtivasAsync(
        CancellationToken cancellationToken = default)
    {
        var contagens = await (
                from notaCategoria in _contexto.NotaCategorias.AsNoTracking()
                join nota in _contexto.Notas.AsNoTracking()
                    on notaCategoria.NotaId equals nota.Id
                where nota.ExcluidaEm == null
                group notaCategoria by notaCategoria.CategoriaId
                into grupo
                select new
                {
                    CategoriaId = grupo.Key,
                    Quantidade = grupo.Count()
                })
            .ToDictionaryAsync(
                contagem => contagem.CategoriaId,
                contagem => contagem.Quantidade,
                cancellationToken);

        return contagens;
    }

    /// <inheritdoc />
    public void Adicionar(Categoria categoria)
    {
        _contexto.Categorias.Add(categoria);
    }

    /// <inheritdoc />
    public void Remover(Categoria categoria)
    {
        _contexto.Categorias.Remove(categoria);
    }
}
