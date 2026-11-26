using NoteKeeper.Dominio.Enums;
using NoteKeeper.Dominio.Excecoes;

namespace NoteKeeper.Dominio.Entidades;

/// <summary>
/// Representa uma anotação criada pelo usuário.
/// </summary>
public sealed class Nota
{
    /// <summary>Tamanho máximo do título de uma nota.</summary>
    public const int TamanhoMaximoTitulo = 120;

    /// <summary>Tamanho máximo da descrição de uma nota.</summary>
    public const int TamanhoMaximoDescricao = 2000;

    private readonly List<Categoria> _categorias = [];

    // Construtor privado exigido pelo EF Core.
    private Nota()
    {
    }

    /// <summary>Identificador da nota.</summary>
    public Guid Id { get; private set; }

    /// <summary>Título da nota.</summary>
    public string Titulo { get; private set; } = string.Empty;

    /// <summary>Descrição opcional da nota.</summary>
    public string? Descricao { get; private set; }

    /// <summary>Prioridade da nota.</summary>
    public PrioridadeNota Prioridade { get; private set; }

    /// <summary>Data de criação em UTC.</summary>
    public DateTime CriadaEm { get; private set; }

    /// <summary>Data da última alteração em UTC.</summary>
    public DateTime AtualizadaEm { get; private set; }

    /// <summary>Data de exclusão em UTC; nula quando a nota está ativa.</summary>
    public DateTime? ExcluidaEm { get; private set; }

    /// <summary>Categorias vinculadas à nota.</summary>
    public IReadOnlyCollection<Categoria> Categorias => _categorias;

    /// <summary>Indica se a nota está na lixeira.</summary>
    public bool EstaNaLixeira => ExcluidaEm.HasValue;

    /// <summary>
    /// Cria uma nova nota.
    /// </summary>
    /// <param name="titulo">Título da nota.</param>
    /// <param name="descricao">Descrição opcional.</param>
    /// <param name="prioridade">Prioridade da nota.</param>
    /// <param name="agoraUtc">Instante atual em UTC.</param>
    public static Nota Criar(
        string titulo,
        string? descricao,
        PrioridadeNota prioridade,
        DateTime agoraUtc)
    {
        ValidarDataUtc(agoraUtc);

        var tituloNormalizado = NormalizarTitulo(titulo);
        var descricaoNormalizada = NormalizarDescricao(descricao);
        ValidarPrioridade(prioridade);

        return new Nota
        {
            Id = Guid.NewGuid(),
            Titulo = tituloNormalizado,
            Descricao = descricaoNormalizada,
            Prioridade = prioridade,
            CriadaEm = agoraUtc,
            AtualizadaEm = agoraUtc
        };
    }

    /// <summary>
    /// Atualiza os dados editáveis da nota.
    /// </summary>
    public void Atualizar(
        string titulo,
        string? descricao,
        PrioridadeNota prioridade,
        DateTime agoraUtc)
    {
        GarantirNotaAtiva("Notas na lixeira não podem ser editadas.");
        ValidarDataUtc(agoraUtc);

        var tituloNormalizado = NormalizarTitulo(titulo);
        var descricaoNormalizada = NormalizarDescricao(descricao);
        ValidarPrioridade(prioridade);

        Titulo = tituloNormalizado;
        Descricao = descricaoNormalizada;
        Prioridade = prioridade;
        AtualizadaEm = agoraUtc;
    }

    /// <summary>
    /// Move a nota ativa para a lixeira.
    /// </summary>
    public void MoverParaLixeira(DateTime agoraUtc)
    {
        if (EstaNaLixeira)
        {
            throw new ExcecaoValidacaoDominio("A nota já está na lixeira.");
        }

        ValidarDataUtc(agoraUtc);

        ExcluidaEm = agoraUtc;
        AtualizadaEm = agoraUtc;
    }

    /// <summary>
    /// Restaura uma nota que está na lixeira.
    /// </summary>
    public void Restaurar(DateTime agoraUtc)
    {
        if (!EstaNaLixeira)
        {
            throw new ExcecaoValidacaoDominio("A nota não está na lixeira.");
        }

        ValidarDataUtc(agoraUtc);

        ExcluidaEm = null;
        AtualizadaEm = agoraUtc;
    }

    /// <summary>
    /// Vincula uma categoria à nota.
    /// </summary>
    public void AdicionarCategoria(Categoria categoria)
    {
        GarantirNotaAtiva("Notas na lixeira não podem receber novas categorias.");
        ArgumentNullException.ThrowIfNull(categoria);

        if (_categorias.Any(c => c.Id == categoria.Id))
        {
            throw new ExcecaoValidacaoDominio("A categoria já está vinculada à nota.");
        }

        _categorias.Add(categoria);
    }

    /// <summary>
    /// Substitui as categorias vinculadas à nota.
    /// </summary>
    public void DefinirCategorias(IEnumerable<Categoria> categorias)
    {
        GarantirNotaAtiva("Notas na lixeira não podem ter suas categorias alteradas.");
        ArgumentNullException.ThrowIfNull(categorias);

        var lista = categorias.ToList();

        if (lista.Any(c => c is null))
        {
            throw new ExcecaoValidacaoDominio("A coleção de categorias não pode conter itens nulos.");
        }

        var ids = new HashSet<Guid>();
        foreach (var categoria in lista)
        {
            if (!ids.Add(categoria.Id))
            {
                throw new ExcecaoValidacaoDominio(
                    "A mesma categoria não pode ser vinculada mais de uma vez.");
            }
        }

        _categorias.Clear();
        _categorias.AddRange(lista);
    }

    private static string NormalizarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ExcecaoValidacaoDominio("O título é obrigatório.");
        }

        var normalizado = titulo.Trim();

        if (normalizado.Length > TamanhoMaximoTitulo)
        {
            throw new ExcecaoValidacaoDominio(
                $"O título deve ter no máximo {TamanhoMaximoTitulo} caracteres.");
        }

        return normalizado;
    }

    private static string? NormalizarDescricao(string? descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            return null;
        }

        var normalizada = descricao.Trim();

        if (normalizada.Length > TamanhoMaximoDescricao)
        {
            throw new ExcecaoValidacaoDominio(
                $"A descrição deve ter no máximo {TamanhoMaximoDescricao} caracteres.");
        }

        return normalizada;
    }

    private static void ValidarPrioridade(PrioridadeNota prioridade)
    {
        if (!Enum.IsDefined(prioridade))
        {
            throw new ExcecaoValidacaoDominio("A prioridade informada é inválida.");
        }
    }

    private static void ValidarDataUtc(DateTime data)
    {
        if (data.Kind != DateTimeKind.Utc)
        {
            throw new ExcecaoValidacaoDominio("A data informada deve estar em UTC.");
        }
    }

    private void GarantirNotaAtiva(string mensagem)
    {
        if (EstaNaLixeira)
        {
            throw new ExcecaoValidacaoDominio(mensagem);
        }
    }
}
