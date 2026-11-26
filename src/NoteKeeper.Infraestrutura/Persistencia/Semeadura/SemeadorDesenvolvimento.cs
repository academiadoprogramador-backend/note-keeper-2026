using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NoteKeeper.Dominio.Entidades;
using NoteKeeper.Dominio.Enums;
using NoteKeeper.Infraestrutura.Persistencia;

namespace NoteKeeper.Infraestrutura.Persistencia.Semeadura;

/// <summary>
/// Cria dados de exemplo para o ambiente de desenvolvimento.
/// </summary>
public static class SemeadorDesenvolvimento
{
    /// <summary>
    /// Executa o seed quando o banco ainda não possui notas nem categorias.
    /// </summary>
    public static async Task SemearAsync(
        NoteKeeperDbContext contexto,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var possuiDados =
            await contexto.Notas.AnyAsync(cancellationToken)
            || await contexto.Categorias.AnyAsync(cancellationToken);

        if (possuiDados)
        {
            return;
        }

        var agora = DateTime.UtcNow;

        var trabalho = Categoria.Criar("Trabalho", agora);
        var pessoal = Categoria.Criar("Pessoal", agora);
        var estudos = Categoria.Criar("Estudos", agora);

        var revisarProposta = Nota.Criar(
            "Revisar proposta do cliente",
            "Conferir escopo, prazo e valores antes de enviar.",
            PrioridadeNota.Alta,
            agora.AddDays(-5));
        revisarProposta.AdicionarCategoria(trabalho);

        var prepararApresentacao = Nota.Criar(
            "Preparar apresentação",
            "Montar os slides da reunião de acompanhamento.",
            PrioridadeNota.Media,
            agora.AddDays(-4));
        prepararApresentacao.AdicionarCategoria(trabalho);
        prepararApresentacao.AdicionarCategoria(estudos);

        var comprarMantimentos = Nota.Criar(
            "Comprar mantimentos",
            "Arroz, feijão, frutas e café.",
            PrioridadeNota.Baixa,
            agora.AddDays(-3));
        comprarMantimentos.AdicionarCategoria(pessoal);

        var lerArtigo = Nota.Criar(
            "Ler artigo sobre EF Core",
            "Revisar boas práticas de mapeamento e migrações.",
            PrioridadeNota.Media,
            agora.AddDays(-2));
        lerArtigo.AdicionarCategoria(estudos);

        var notaAntiga = Nota.Criar(
            "Nota antiga para restaurar",
            "Exemplo de nota disponível na lixeira.",
            PrioridadeNota.Baixa,
            agora.AddDays(-6));
        notaAntiga.AdicionarCategoria(pessoal);
        notaAntiga.MoverParaLixeira(agora.AddDays(-1));

        var categorias = new[] { trabalho, pessoal, estudos };
        var notas = new[]
        {
            revisarProposta,
            prepararApresentacao,
            comprarMantimentos,
            lerArtigo,
            notaAntiga
        };

        contexto.Categorias.AddRange(categorias);
        contexto.Notas.AddRange(notas);

        await contexto.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Seed de desenvolvimento aplicado: {QuantidadeCategorias} categorias e {QuantidadeNotas} notas.",
            categorias.Length,
            notas.Length);
    }
}
