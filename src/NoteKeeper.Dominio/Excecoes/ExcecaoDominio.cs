namespace NoteKeeper.Dominio.Excecoes;

/// <summary>
/// Representa uma violação de regra de domínio.
/// </summary>
public abstract class ExcecaoDominio : Exception
{
    /// <summary>
    /// Cria uma exceção de domínio com a mensagem informada.
    /// </summary>
    protected ExcecaoDominio(string mensagem)
        : base(mensagem)
    {
    }

    /// <summary>
    /// Cria uma exceção de domínio com a mensagem e a causa informadas.
    /// </summary>
    protected ExcecaoDominio(string mensagem, Exception excecaoInterna)
        : base(mensagem, excecaoInterna)
    {
    }
}
