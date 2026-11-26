namespace NoteKeeper.Dominio.Excecoes;

/// <summary>
/// Indica um conflito de unicidade ou de vínculo entre entidades.
/// </summary>
public sealed class ExcecaoConflitoDominio : ExcecaoDominio
{
    /// <summary>
    /// Cria uma exceção de conflito com a mensagem informada.
    /// </summary>
    public ExcecaoConflitoDominio(string mensagem)
        : base(mensagem)
    {
    }

    /// <summary>
    /// Cria uma exceção de conflito com a mensagem e a causa informadas.
    /// </summary>
    public ExcecaoConflitoDominio(string mensagem, Exception excecaoInterna)
        : base(mensagem, excecaoInterna)
    {
    }
}
