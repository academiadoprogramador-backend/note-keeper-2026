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
        CancellationToken cancellationToken = default)
    {
        return _contexto.Categorias.FirstOrDefaultAsync(
            categoria => categoria.Id == id,
            cancellationToken);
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
