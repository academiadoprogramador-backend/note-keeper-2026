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
            rastrear: false,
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

    /// <inheritdoc />
    public async Task<ResultadoOperacaoNota> MoverParaLixeiraAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var nota = await _notaRepositorio.ObterPorIdAsync(
            id,
            cancellationToken: cancellationToken);

        if (nota is null)
        {
            return new ResultadoOperacaoNota(StatusOperacaoNota.NaoEncontrada);
        }

        nota.MoverParaLixeira(_relogio.AgoraUtc);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return new ResultadoOperacaoNota(StatusOperacaoNota.Sucesso);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<NotaLixeiraDto>> ListarNaLixeiraAsync(
        CancellationToken cancellationToken = default)
    {
        var notas = await _notaRepositorio.ObterNaLixeiraAsync(
            cancellationToken);

        return notas.Select(MapearLixeira).ToArray();
    }

    /// <inheritdoc />
    public async Task<NotaLixeiraDto?> ObterNaLixeiraAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var nota = await _notaRepositorio.ObterPorIdAsync(
            id,
            incluirExcluidas: true,
            rastrear: false,
            cancellationToken: cancellationToken);

        return nota is null || !nota.EstaNaLixeira
            ? null
            : MapearLixeira(nota);
    }

    /// <inheritdoc />
    public async Task<ResultadoOperacaoNota> RestaurarAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var nota = await _notaRepositorio.ObterPorIdAsync(
            id,
            incluirExcluidas: true,
            cancellationToken: cancellationToken);

        if (nota is null)
        {
            return new ResultadoOperacaoNota(StatusOperacaoNota.NaoEncontrada);
        }

        if (!nota.EstaNaLixeira)
        {
            return new ResultadoOperacaoNota(StatusOperacaoNota.NotaAtiva);
        }

        nota.Restaurar(_relogio.AgoraUtc);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return new ResultadoOperacaoNota(StatusOperacaoNota.Sucesso);
    }

    /// <inheritdoc />
    public async Task<ResultadoOperacaoNota> ExcluirDefinitivamenteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var nota = await _notaRepositorio.ObterPorIdAsync(
            id,
            incluirExcluidas: true,
            cancellationToken: cancellationToken);

        if (nota is null)
        {
            return new ResultadoOperacaoNota(StatusOperacaoNota.NaoEncontrada);
        }

        if (!nota.EstaNaLixeira)
        {
            return new ResultadoOperacaoNota(StatusOperacaoNota.NotaAtiva);
        }

        _notaRepositorio.Remover(nota);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return new ResultadoOperacaoNota(StatusOperacaoNota.Sucesso);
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
        var categorias = MapearCategorias(nota);

        return new NotaDto(
            nota.Id,
            nota.Titulo,
            nota.Descricao,
            nota.Prioridade,
            categorias,
            nota.CriadaEm,
            nota.AtualizadaEm);
    }

    private static NotaLixeiraDto MapearLixeira(Nota nota)
    {
        var excluidaEm = nota.ExcluidaEm
            ?? throw new InvalidOperationException(
                "Uma nota listada na lixeira deve ter ExcluidaEm preenchido.");

        return new NotaLixeiraDto(
            nota.Id,
            nota.Titulo,
            nota.Prioridade,
            MapearCategorias(nota),
            excluidaEm);
    }

    private static CategoriaResumoDto[] MapearCategorias(Nota nota)
    {
        return nota.Categorias
            .OrderBy(categoria => categoria.Titulo)
            .Select(categoria => new CategoriaResumoDto(
                categoria.Id,
                categoria.Titulo))
            .ToArray();
    }
}
