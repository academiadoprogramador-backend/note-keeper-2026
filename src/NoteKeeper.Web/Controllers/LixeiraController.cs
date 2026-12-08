using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Notas;
using NoteKeeper.Web.ViewModels;

namespace NoteKeeper.Web.Controllers;

/// <summary>
/// Controller responsável pela listagem, restauração e exclusão definitiva
/// de notas na lixeira.
/// </summary>
[Route("lixeira")]
public sealed class LixeiraController : Controller
{
    private readonly INotaServico _notaServico;

    /// <summary>
    /// Cria o controller da lixeira.
    /// </summary>
    public LixeiraController(INotaServico notaServico)
    {
        _notaServico = notaServico;
    }

    /// <summary>
    /// Lista as notas que estão na lixeira.
    /// </summary>
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var notas = await _notaServico.ListarNaLixeiraAsync(cancellationToken);

        var modelo = new LixeiraIndexViewModel
        {
            Notas = notas.Select(Mapear).ToArray()
        };

        return View(modelo);
    }

    /// <summary>
    /// Restaura uma nota que está na lixeira.
    /// </summary>
    [HttpPost("{id:guid}/restaurar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restaurar(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var resultado = await _notaServico.RestaurarAsync(id, cancellationToken);

        switch (resultado.Status)
        {
            case StatusOperacaoNota.NaoEncontrada:
                return NotFound();

            case StatusOperacaoNota.NotaAtiva:
                TempData["Erro"] = "A nota não está na lixeira.";

                return RedirectToAction(nameof(Index));

            default:
                TempData["Sucesso"] = "Nota restaurada com sucesso.";

                return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Exibe a confirmação para excluir definitivamente uma nota da lixeira.
    /// </summary>
    [HttpGet("{id:guid}/excluir-definitivamente")]
    public async Task<IActionResult> ExcluirDefinitivamente(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var nota = await _notaServico.ObterNaLixeiraAsync(id, cancellationToken);

        if (nota is null)
        {
            return NotFound();
        }

        return View(Mapear(nota));
    }

    /// <summary>
    /// Exclui definitivamente uma nota que está na lixeira.
    /// </summary>
    [HttpPost("{id:guid}/excluir-definitivamente")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirDefinitivamenteConfirmado(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var resultado = await _notaServico.ExcluirDefinitivamenteAsync(
            id,
            cancellationToken);

        switch (resultado.Status)
        {
            case StatusOperacaoNota.NaoEncontrada:
                return NotFound();

            case StatusOperacaoNota.NotaAtiva:
                TempData["Erro"] =
                    "Apenas notas na lixeira podem ser excluídas definitivamente.";

                return RedirectToAction("Index", "Notas");

            default:
                TempData["Sucesso"] = "Nota excluída definitivamente.";

                return RedirectToAction(nameof(Index));
        }
    }

    private static NotaLixeiraViewModel Mapear(NotaLixeiraDto nota)
    {
        return new NotaLixeiraViewModel
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Prioridade = nota.Prioridade,
            Categorias = nota.Categorias
                .Select(categoria => categoria.Titulo)
                .ToArray(),
            ExcluidaEm = nota.ExcluidaEm
        };
    }
}
