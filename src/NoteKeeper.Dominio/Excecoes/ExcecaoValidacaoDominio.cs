namespace NoteKeeper.Dominio.Excecoes;

/// <summary>
/// Indica que uma invariante de domínio foi violada.
/// </summary>
public sealed class ExcecaoValidacaoDominio : ExcecaoDominio
{
    /// <summary>
    /// Cria uma exceção de validação com a mensagem informada.
    /// </summary>
    public ExcecaoValidacaoDominio(string mensagem)
        : base(mensagem)
    {
    }
}
