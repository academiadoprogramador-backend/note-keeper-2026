using NoteKeeper.Aplicacao.Comum;

namespace NoteKeeper.TestesUnitarios.Aplicacao.Fakes;

/// <summary>
/// Unidade de trabalho em memória para os testes de aplicação.
/// </summary>
internal sealed class UnidadeDeTrabalhoFake : IUnidadeDeTrabalho
{
    /// <summary>Quantidade de vezes que a persistência foi solicitada.</summary>
    public int Chamadas { get; private set; }

    /// <inheritdoc />
    public Task<int> SalvarAlteracoesAsync(
        CancellationToken cancellationToken = default)
    {
        Chamadas++;
        return Task.FromResult(1);
    }
}
