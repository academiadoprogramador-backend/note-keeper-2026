using NoteKeeper.Aplicacao.Categorias;
using NoteKeeper.Aplicacao.Comum;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Dominio.Excecoes;

namespace NoteKeeper.Aplicacao.Notas;

/// <summary>
/// Implementa os casos de uso de gerenciamento de notas ativas.
/// </summary>
public sealed class NotaServico : INotaServico
{
    /// <summary>Mensagem usada quando uma categoria informada não existe.</summary>
    public const string MensagemCategoriaInvalida =
        "Uma ou mais categorias informadas não existem.";

    /// <summary>Mensagem usada quando a mesma categoria é informada mais de uma vez.</summary>
    public const string MensagemCategoriaRepetida =
        "A mesma categoria não pode ser vinculada mais de uma vez.";

    private readonly INotaRepositorio _notaRepositorio;
    private readonly ICategoriaRepositorio _categoriaRepositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IRelogio _relogio;

    /// <summary>
    /// Cria o serviço de notas.
    /// </summary>
    public NotaServico(
        INotaRepositorio notaRepositorio,
        ICategoriaRepositorio categoriaRepositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IRelogio relogio)
    {
        _notaRepositorio = notaRepositorio;
        _categoriaRepositorio = categoriaRepositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _relogio = relogio;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<NotaDto>> ListarAsync(
        Guid? categoriaId = null,
        PrioridadeNota? prioridade = null,
        CancellationToken cancellationToken = default)
    {
        var notas = await _notaRepositorio.ObterAtivasAsync(
            categoriaId,
            prioridade,
            cancellationToken);

        return notas.Select(Mapear).ToArray();
    }

    /// <inheritdoc />
    public async Task<NotaDto?> ObterAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var nota = await _notaRepositorio.ObterPorIdAsync(
            id,
            cancellationToken: cancellationToken);

        return nota is null ? null : Mapear(nota);
    }

    /// <inheritdoc />
    public async Task<NotaDto> CriarAsync(
        string titulo,
        string? descricao,
        PrioridadeNota prioridade,
        IReadOnlyCollection<Guid> categoriaIds,
        CancellationToken cancellationToken = default)
    {
        var nota = Nota.Criar(titulo, descricao, prioridade, _relogio.AgoraUtc);
        var categorias = await ResolverCategoriasAsync(
            categoriaIds,
            cancellationToken);

        nota.DefinirCategorias(categorias);
        _notaRepositorio.Adicionar(nota);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return Mapear(nota);
    }

    /// <inheritdoc />
    public async Task<NotaDto?> EditarAsync(
        Guid id,
        string titulo,
        string? descricao,
        PrioridadeNota prioridade,
        IReadOnlyCollection<Guid> categoriaIds,
        CancellationToken cancellationToken = default)
    {
        var nota = await _notaRepositorio.ObterPorIdAsync(
            id,
            cancellationToken: cancellationToken);

        if (nota is null)
        {
            return null;
        }

        var categorias = await ResolverCategoriasAsync(
            categoriaIds,
            cancellationToken);

        nota.Atualizar(titulo, descricao, prioridade, _relogio.AgoraUtc);
        nota.DefinirCategorias(categorias);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return Mapear(nota);
    }

    private async Task<IReadOnlyList<Categoria>> ResolverCategoriasAsync(
        IReadOnlyCollection<Guid> categoriaIds,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(categoriaIds);

        var identificadores = categoriaIds.ToArray();

        if (identificadores.Distinct().Count() != identificadores.Length)
        {
            throw new ExcecaoValidacaoDominio(MensagemCategoriaRepetida);
        }

        if (identificadores.Length == 0)
        {
            return [];
        }

        var categorias = await _categoriaRepositorio.ObterPorIdsAsync(
            identificadores,
            cancellationToken);

        if (categorias.Count != identificadores.Length)
        {
            throw new ExcecaoValidacaoDominio(MensagemCategoriaInvalida);
        }

        return categorias;
    }

    private static NotaDto Mapear(Nota nota)
    {
        var categorias = nota.Categorias
            .OrderBy(categoria => categoria.Titulo)
            .Select(categoria => new CategoriaResumoDto(
                categoria.Id,
                categoria.Titulo))
            .ToArray();

        return new NotaDto(
            nota.Id,
            nota.Titulo,
            nota.Descricao,
            nota.Prioridade,
            categorias,
            nota.CriadaEm,
            nota.AtualizadaEm);
    }
}
