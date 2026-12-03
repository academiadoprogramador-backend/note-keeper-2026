namespace NoteKeeper.Aplicacao.Notas;

/// <summary>
/// Indica o desfecho de uma operação sobre uma nota.
/// </summary>
public enum StatusOperacaoNota
{
    /// <summary>A operação foi concluída com sucesso.</summary>
    Sucesso = 1,

    /// <summary>A nota não existe.</summary>
    NaoEncontrada = 2,

    /// <summary>A nota está ativa e não pode ser operada como item da lixeira.</summary>
    NotaAtiva = 3
}
