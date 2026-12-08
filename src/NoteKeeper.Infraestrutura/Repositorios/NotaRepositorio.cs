using Microsoft.EntityFrameworkCore;
using NoteKeeper.Aplicacao.Notas;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Infraestrutura.Persistencia;

namespace NoteKeeper.Infraestrutura.Repositorios;

/// <summary>
/// Implementa a persistência de notas com EF Core.
/// </summary>
public sealed class NotaRepositorio : INotaRepositorio
{
    private readonly NoteKeeperDbContext _contexto;

    /// <summary>
    /// Cria o repositório de notas.
    /// </summary>
    public NotaRepositorio(NoteKeeperDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Nota>> ObterAtivasAsync(
        Guid? categoriaId = null,
        PrioridadeNota? prioridade = null,
        CancellationToken cancellationToken = default)
    {
        var consulta = _contexto.Notas
            .AsNoTracking()
            .Include(nota => nota.Categorias)
            .Where(nota => nota.ExcluidaEm == null);

        if (categoriaId.HasValue)
        {
            consulta = consulta.Where(nota =>
                nota.Categorias.Any(categoria => categoria.Id == categoriaId.Value));
        }

        if (prioridade.HasValue)
        {
            consulta = consulta.Where(nota => nota.Prioridade == prioridade.Value);
        }

        return await consulta
            .OrderByDescending(nota =>
                nota.Prioridade == PrioridadeNota.Alta ? 3
                : nota.Prioridade == PrioridadeNota.Media ? 2
                : 1)
            .ThenByDescending(nota => nota.CriadaEm)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Nota>> ObterNaLixeiraAsync(
        CancellationToken cancellationToken = default)
    {
        return await _contexto.Notas
            .AsNoTracking()
            .Include(nota => nota.Categorias)
            .Where(nota => nota.ExcluidaEm != null)
            .OrderByDescending(nota => nota.ExcluidaEm)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Nota?> ObterPorIdAsync(
        Guid id,
        bool incluirExcluidas = false,
        bool rastrear = true,
        CancellationToken cancellationToken = default)
    {
        var consulta = _contexto.Notas
            .Include(nota => nota.Categorias)
            .AsQueryable();

        if (!rastrear)
        {
            consulta = consulta.AsNoTracking();
        }

        if (!incluirExcluidas)
        {
            consulta = consulta.Where(nota => nota.ExcluidaEm == null);
        }

        return await consulta.FirstOrDefaultAsync(
            nota => nota.Id == id,
            cancellationToken);
    }

    /// <inheritdoc />
    public void Adicionar(Nota nota)
    {
        _contexto.Notas.Add(nota);
    }

    /// <inheritdoc />
    public void Remover(Nota nota)
    {
        _contexto.Notas.Remove(nota);
    }
}
