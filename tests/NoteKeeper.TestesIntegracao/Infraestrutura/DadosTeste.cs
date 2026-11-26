using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Infraestrutura.Persistencia;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Cria dados reutilizáveis para os testes de persistência.
/// </summary>
internal static class DadosTeste
{
    /// <summary>Instante fixo usado como referência nos testes.</summary>
    public static readonly DateTime AgoraUtc =
        new(2026, 11, 26, 12, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Cria e persiste uma categoria.
    /// </summary>
    public static async Task<Categoria> AdicionarCategoriaAsync(
        NoteKeeperDbContext contexto,
        string titulo,
        DateTime? criadaEm = null)
    {
        var categoria = Categoria.Criar(titulo, criadaEm ?? AgoraUtc);
        contexto.Categorias.Add(categoria);
        await contexto.SaveChangesAsync();
        return categoria;
    }

    /// <summary>
    /// Cria e persiste uma nota, opcionalmente vinculada a categorias.
    /// </summary>
    public static async Task<Nota> AdicionarNotaAsync(
        NoteKeeperDbContext contexto,
        string titulo,
        PrioridadeNota prioridade,
        DateTime? criadaEm = null,
        params Categoria[] categorias)
    {
        var nota = Nota.Criar(titulo, null, prioridade, criadaEm ?? AgoraUtc);

        foreach (var categoria in categorias)
        {
            nota.AdicionarCategoria(categoria);
        }

        contexto.Notas.Add(nota);
        await contexto.SaveChangesAsync();
        return nota;
    }
}
