namespace NoteKeeper.Aplicacao.Comum;

/// <summary>
/// Define a fronteira transacional dos casos de uso.
/// </summary>
public interface IUnidadeDeTrabalho
{
    /// <summary>
    /// Persiste as alterações pendentes no contexto.
    /// </summary>
    Task<int> SalvarAlteracoesAsync(
        CancellationToken cancellationToken = default);
}
