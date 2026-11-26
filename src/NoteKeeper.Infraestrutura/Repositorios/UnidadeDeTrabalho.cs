using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Aplicacao.Comum;
using NoteKeeper.Dominio.Excecoes;
using NoteKeeper.Infraestrutura.Persistencia;

namespace NoteKeeper.Infraestrutura.Repositorios;

/// <summary>
/// Implementa a unidade de trabalho com EF Core.
/// </summary>
public sealed class UnidadeDeTrabalho : IUnidadeDeTrabalho
{
    private readonly NoteKeeperDbContext _contexto;

    /// <summary>
    /// Cria a unidade de trabalho.
    /// </summary>
    public UnidadeDeTrabalho(NoteKeeperDbContext contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public async Task<int> SalvarAlteracoesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _contexto.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException excecao)
            when (excecao.InnerException is SqlException sqlException)
        {
            if (sqlException.Number is 2601 or 2627)
            {
                throw new ExcecaoConflitoDominio(
                    "Já existe uma categoria com este título.",
                    excecao);
            }

            if (sqlException.Number == 547)
            {
                throw new ExcecaoConflitoDominio(
                    "A operação não pôde ser concluída porque existem vínculos com notas.",
                    excecao);
            }

            throw;
        }
    }
}
