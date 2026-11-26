using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Infraestrutura.Persistencia;

namespace NoteKeeper.TestesIntegracao.Infraestrutura;

/// <summary>
/// Verifica o esquema aplicado e as conversões configuradas no mapeamento.
/// </summary>
[TestClass]
public sealed class MapeamentoTestes
{
    [TestMethod]
    public async Task Migracao_DeveCriarTabelasIndicesEChavesEstrangeiras()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        // Agir
        var migracoes = await contexto.Database.GetAppliedMigrationsAsync();

        // Verificar
        Assert.IsTrue(migracoes.Any(migracao =>
            migracao.EndsWith("_CriacaoInicial", StringComparison.Ordinal)));

        Assert.AreEqual(3, await ContarAsync(contexto,
            """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_NAME IN ('Notas', 'Categorias', 'NotaCategoria')
            """));

        Assert.AreEqual(1, await ContarAsync(contexto,
            """
            SELECT COUNT(*)
            FROM sys.indexes
            WHERE name = 'IX_Categorias_TituloNormalizado' AND is_unique = 1
            """));

        Assert.AreEqual(1, await ContarAsync(contexto,
            """
            SELECT COUNT(*)
            FROM sys.indexes
            WHERE name = 'IX_NotaCategoria_CategoriaId'
            """));

        Assert.AreEqual("CASCADE", await EscalarAsync(contexto,
            """
            SELECT delete_referential_action_desc
            FROM sys.foreign_keys
            WHERE name = 'FK_NotaCategoria_Notas_NotaId'
            """));

        Assert.AreEqual("NO_ACTION", await EscalarAsync(contexto,
            """
            SELECT delete_referential_action_desc
            FROM sys.foreign_keys
            WHERE name = 'FK_NotaCategoria_Categorias_CategoriaId'
            """));
    }

    [TestMethod]
    public async Task Datas_DevemSerMaterializadasComoUtc()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        var categoria = await DadosTeste.AdicionarCategoriaAsync(
            contexto, "Trabalho", DadosTeste.AgoraUtc.AddDays(-2));

        var nota = await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota na lixeira", PrioridadeNota.Media,
            DadosTeste.AgoraUtc.AddDays(-1), categoria);
        nota.MoverParaLixeira(DadosTeste.AgoraUtc);
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();

        // Agir
        var categoriaCarregada = await contexto.Categorias
            .SingleAsync(item => item.Id == categoria.Id);
        var notaCarregada = await contexto.Notas
            .SingleAsync(item => item.Id == nota.Id);

        // Verificar
        Assert.AreEqual(DateTimeKind.Utc, categoriaCarregada.CriadaEm.Kind);
        Assert.AreEqual(DateTimeKind.Utc, categoriaCarregada.AtualizadaEm.Kind);
        Assert.AreEqual(DateTimeKind.Utc, notaCarregada.CriadaEm.Kind);
        Assert.AreEqual(DateTimeKind.Utc, notaCarregada.AtualizadaEm.Kind);
        Assert.AreEqual(DateTimeKind.Utc, notaCarregada.ExcluidaEm?.Kind);
    }

    [TestMethod]
    public async Task Prioridade_DeveSerPersistidaComoString()
    {
        // Organizar
        await using var banco = await SqlServerTestesFixture.CriarBancoAsync();
        var contexto = banco.Contexto;

        var nota = await DadosTeste.AdicionarNotaAsync(
            contexto, "Nota de alta prioridade", PrioridadeNota.Alta);
        contexto.ChangeTracker.Clear();

        // Agir
        var prioridade = await EscalarAsync(contexto,
            "SELECT Prioridade FROM Notas WHERE Id = @Id",
            ("@Id", nota.Id));

        // Verificar
        Assert.AreEqual("Alta", prioridade);
    }

    private static async Task<int> ContarAsync(
        NoteKeeperDbContext contexto,
        string sql)
    {
        var resultado = await EscalarAsync(contexto, sql);
        return Convert.ToInt32(resultado);
    }

    private static async Task<object?> EscalarAsync(
        NoteKeeperDbContext contexto,
        string sql,
        params (string Nome, object Valor)[] parametros)
    {
        var conexao = contexto.Database.GetDbConnection();
        await conexao.OpenAsync();

        try
        {
            await using var comando = conexao.CreateCommand();
            comando.CommandText = sql;

            foreach (var (nome, valor) in parametros)
            {
                var parametro = comando.CreateParameter();
                parametro.ParameterName = nome;
                parametro.Value = valor;
                comando.Parameters.Add(parametro);
            }

            return await comando.ExecuteScalarAsync();
        }
        finally
        {
            await conexao.CloseAsync();
        }
    }
}
