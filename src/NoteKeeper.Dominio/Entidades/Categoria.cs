using System.Text.RegularExpressions;
using NoteKeeper.Dominio.Excecoes;

namespace NoteKeeper.Dominio.Entidades;

/// <summary>
/// Representa uma categoria usada para organizar notas.
/// </summary>
public sealed class Categoria
{
    /// <summary>Tamanho máximo do título de uma categoria.</summary>
    public const int TamanhoMaximoTitulo = 60;

    private static readonly Regex EspacosEmSequencia =
        new(@"\s+", RegexOptions.Compiled);

    private readonly List<Nota> _notas = [];

    // Construtor privado exigido pelo EF Core.
    private Categoria()
    {
    }

    /// <summary>Identificador da categoria.</summary>
    public Guid Id { get; private set; }

    /// <summary>Título da categoria, já normalizado.</summary>
    public string Titulo { get; private set; } = string.Empty;

    /// <summary>Título em maiúsculas invariantes, usado para unicidade.</summary>
    public string TituloNormalizado { get; private set; } = string.Empty;

    /// <summary>Data de criação em UTC.</summary>
    public DateTime CriadaEm { get; private set; }

    /// <summary>Data da última alteração em UTC.</summary>
    public DateTime AtualizadaEm { get; private set; }

    /// <summary>Notas vinculadas, incluindo as que estão na lixeira.</summary>
    public IReadOnlyCollection<Nota> Notas => _notas;

    /// <summary>
    /// Cria uma nova categoria.
    /// </summary>
    /// <param name="titulo">Título da categoria.</param>
    /// <param name="agoraUtc">Instante atual em UTC.</param>
    public static Categoria Criar(string titulo, DateTime agoraUtc)
    {
        ValidarDataUtc(agoraUtc);

        var tituloNormalizado = NormalizarTitulo(titulo);
        ValidarTitulo(tituloNormalizado);

        return new Categoria
        {
            Id = Guid.NewGuid(),
            Titulo = tituloNormalizado,
            TituloNormalizado = tituloNormalizado.ToUpperInvariant(),
            CriadaEm = agoraUtc,
            AtualizadaEm = agoraUtc
        };
    }

    /// <summary>
    /// Renomeia a categoria.
    /// </summary>
    /// <param name="titulo">Novo título da categoria.</param>
    /// <param name="agoraUtc">Instante atual em UTC.</param>
    public void Renomear(string titulo, DateTime agoraUtc)
    {
        ValidarDataUtc(agoraUtc);

        var tituloNormalizado = NormalizarTitulo(titulo);
        ValidarTitulo(tituloNormalizado);

        Titulo = tituloNormalizado;
        TituloNormalizado = tituloNormalizado.ToUpperInvariant();
        AtualizadaEm = agoraUtc;
    }

    /// <summary>
    /// Remove espaços nas extremidades e colapsa espaços internos.
    /// </summary>
    /// <param name="titulo">Título a ser normalizado.</param>
    public static string NormalizarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ExcecaoValidacaoDominio("O título da categoria é obrigatório.");
        }

        return EspacosEmSequencia.Replace(titulo.Trim(), " ");
    }

    /// <summary>
    /// Retorna o título normalizado em maiúsculas invariantes para comparação.
    /// </summary>
    /// <param name="titulo">Título a ser normalizado.</param>
    public static string NormalizarTituloParaComparacao(string titulo)
    {
        return NormalizarTitulo(titulo).ToUpperInvariant();
    }

    private static void ValidarTitulo(string tituloNormalizado)
    {
        if (tituloNormalizado.Length > TamanhoMaximoTitulo)
        {
            throw new ExcecaoValidacaoDominio(
                $"O título da categoria deve ter no máximo {TamanhoMaximoTitulo} caracteres.");
        }

        if (tituloNormalizado.ToUpperInvariant().Length > TamanhoMaximoTitulo)
        {
            throw new ExcecaoValidacaoDominio(
                $"O título normalizado da categoria deve ter no máximo {TamanhoMaximoTitulo} caracteres.");
        }
    }

    private static void ValidarDataUtc(DateTime data)
    {
        if (data.Kind != DateTimeKind.Utc)
        {
            throw new ExcecaoValidacaoDominio("A data informada deve estar em UTC.");
        }
    }
}
