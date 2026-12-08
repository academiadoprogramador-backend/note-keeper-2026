using NoteKeeper.Aplicacao.Comum;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Excecoes;

namespace NoteKeeper.Aplicacao.Categorias;

/// <summary>
/// Implementa os casos de uso de gerenciamento de categorias.
/// </summary>
public sealed class CategoriaServico : ICategoriaServico
{
    /// <summary>Mensagem usada quando o título já pertence a outra categoria.</summary>
    public const string MensagemTituloDuplicado =
        "Já existe uma categoria com este título.";

    private readonly ICategoriaRepositorio _categoriaRepositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IRelogio _relogio;

    /// <summary>
    /// Cria o serviço de categorias.
    /// </summary>
    public CategoriaServico(
        ICategoriaRepositorio categoriaRepositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IRelogio relogio)
    {
        _categoriaRepositorio = categoriaRepositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _relogio = relogio;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CategoriaListaDto>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        var categorias = await _categoriaRepositorio.ObterTodasAsync(
            cancellationToken);

        var quantidades = await _categoriaRepositorio
            .ObterQuantidadesNotasAtivasAsync(cancellationToken);

        return categorias
            .Select(categoria => new CategoriaListaDto(
                categoria.Id,
                categoria.Titulo,
                quantidades.GetValueOrDefault(categoria.Id)))
            .ToArray();
    }

    /// <inheritdoc />
    public async Task<CategoriaDto?> ObterAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var categoria = await _categoriaRepositorio.ObterPorIdAsync(
            id,
            cancellationToken: cancellationToken,
            rastrear: false);

        return categoria is null ? null : Mapear(categoria);
    }

    /// <inheritdoc />
    public async Task<CategoriaExclusaoDto?> ObterParaExclusaoAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var categoria = await _categoriaRepositorio.ObterPorIdAsync(
            id,
            cancellationToken: cancellationToken,
            rastrear: false);

        if (categoria is null)
        {
            return null;
        }

        var quantidadeNotas = await _categoriaRepositorio
            .ContarNotasVinculadasAsync(id, cancellationToken);

        return new CategoriaExclusaoDto(
            categoria.Id,
            categoria.Titulo,
            quantidadeNotas);
    }

    /// <inheritdoc />
    public async Task<CategoriaDto> CriarAsync(
        string titulo,
        CancellationToken cancellationToken = default)
    {
        var tituloNormalizado = Categoria.NormalizarTitulo(titulo);

        if (await _categoriaRepositorio.ExisteTituloAsync(
                tituloNormalizado,
                cancellationToken: cancellationToken))
        {
            throw new ExcecaoConflitoDominio(MensagemTituloDuplicado);
        }

        var categoria = Categoria.Criar(tituloNormalizado, _relogio.AgoraUtc);

        _categoriaRepositorio.Adicionar(categoria);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return Mapear(categoria);
    }

    /// <inheritdoc />
    public async Task<CategoriaDto?> RenomearAsync(
        Guid id,
        string titulo,
        CancellationToken cancellationToken = default)
    {
        var categoria = await _categoriaRepositorio.ObterPorIdAsync(
            id,
            cancellationToken);

        if (categoria is null)
        {
            return null;
        }

        var tituloNormalizado = Categoria.NormalizarTitulo(titulo);

        if (await _categoriaRepositorio.ExisteTituloAsync(
                tituloNormalizado,
                id,
                cancellationToken))
        {
            throw new ExcecaoConflitoDominio(MensagemTituloDuplicado);
        }

        categoria.Renomear(tituloNormalizado, _relogio.AgoraUtc);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return Mapear(categoria);
    }

    /// <inheritdoc />
    public async Task<ResultadoExclusaoCategoria> ExcluirAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var categoria = await _categoriaRepositorio.ObterPorIdAsync(
            id,
            cancellationToken);

        if (categoria is null)
        {
            return new ResultadoExclusaoCategoria(
                StatusExclusaoCategoria.NaoEncontrada);
        }

        var quantidadeNotas = await _categoriaRepositorio
            .ContarNotasVinculadasAsync(id, cancellationToken);

        if (quantidadeNotas > 0)
        {
            return new ResultadoExclusaoCategoria(
                StatusExclusaoCategoria.PossuiNotas,
                quantidadeNotas);
        }

        _categoriaRepositorio.Remover(categoria);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return new ResultadoExclusaoCategoria(StatusExclusaoCategoria.Excluida);
    }

    private static CategoriaDto Mapear(Categoria categoria)
    {
        return new CategoriaDto(
            categoria.Id,
            categoria.Titulo,
            categoria.CriadaEm,
            categoria.AtualizadaEm);
    }
}
