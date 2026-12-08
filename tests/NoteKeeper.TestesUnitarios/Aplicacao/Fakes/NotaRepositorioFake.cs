using NoteKeeper.Aplicacao.Notas;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;

namespace NoteKeeper.TestesUnitarios.Aplicacao.Fakes;

/// <summary>
/// Repositório de notas em memória para os testes de aplicação.
/// </summary>
internal sealed class NotaRepositorioFake : INotaRepositorio
{
    /// <summary>Notas disponíveis no repositório, incluindo as da lixeira.</summary>
    public List<Nota> Notas { get; } = [];

    /// <summary>Notas adicionadas pelo serviço.</summary>
    public List<Nota> Adicionadas { get; } = [];

    /// <summary>Notas removidas pelo serviço.</summary>
    public List<Nota> Removidas { get; } = [];

    /// <inheritdoc />
    public Task<IReadOnlyList<Nota>> ObterAtivasAsync(
        Guid? categoriaId = null,
        PrioridadeNota? prioridade = null,
        CancellationToken cancellationToken = default)
    {
        var consulta = Notas.Where(nota => nota.ExcluidaEm == null);

        if (categoriaId.HasValue)
        {
            consulta = consulta.Where(nota => nota.Categorias
                .Any(categoria => categoria.Id == categoriaId.Value));
        }

        if (prioridade.HasValue)
        {
            consulta = consulta.Where(nota => nota.Prioridade == prioridade.Value);
        }

        IReadOnlyList<Nota> notas = consulta
            .OrderByDescending(nota =>
                nota.Prioridade == PrioridadeNota.Alta ? 3
                : nota.Prioridade == PrioridadeNota.Media ? 2
                : 1)
            .ThenByDescending(nota => nota.CriadaEm)
            .ToArray();

        return Task.FromResult(notas);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<Nota>> ObterNaLixeiraAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Nota> notas = Notas
            .Where(nota => nota.ExcluidaEm != null)
            .OrderByDescending(nota => nota.ExcluidaEm)
            .ToArray();

        return Task.FromResult(notas);
    }

    /// <inheritdoc />
    public Task<Nota?> ObterPorIdAsync(
        Guid id,
        bool incluirExcluidas = false,
        bool rastrear = true,
        CancellationToken cancellationToken = default)
    {
        var nota = Notas.FirstOrDefault(nota =>
            nota.Id == id && (incluirExcluidas || nota.ExcluidaEm == null));

        return Task.FromResult(nota);
    }

    /// <inheritdoc />
    public void Adicionar(Nota nota)
    {
        Notas.Add(nota);
        Adicionadas.Add(nota);
    }

    /// <inheritdoc />
    public void Remover(Nota nota)
    {
        Notas.Remove(nota);
        Removidas.Add(nota);
    }
}
