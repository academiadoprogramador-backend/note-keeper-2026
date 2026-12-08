using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Categorias;
using NoteKeeper.Dominio.Excecoes;
using NoteKeeper.Web.ViewModels;

namespace NoteKeeper.Web.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de categorias.
/// </summary>
[Route("categorias")]
public sealed class CategoriasController : Controller
{
    private readonly ICategoriaServico _categoriaServico;

    /// <summary>
    /// Cria o controller de categorias.
    /// </summary>
    public CategoriasController(ICategoriaServico categoriaServico)
    {
        _categoriaServico = categoriaServico;
    }

    /// <summary>
    /// Lista todas as categorias.
    /// </summary>
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var categorias = await _categoriaServico.ListarAsync(cancellationToken);

        var modelos = categorias
            .Select(categoria => new CategoriaListaViewModel(
                categoria.Id,
                categoria.Titulo,
                categoria.QuantidadeNotasAtivas))
            .ToArray();

        return View(modelos);
    }

    /// <summary>
    /// Exibe o formulário de criação.
    /// </summary>
    [HttpGet("nova")]
    public IActionResult Criar()
    {
        return View(new CategoriaFormularioViewModel());
    }

    /// <summary>
    /// Cria uma categoria.
    /// </summary>
    [HttpPost("nova")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(
        CategoriaFormularioViewModel modelo,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        try
        {
            await _categoriaServico.CriarAsync(modelo.Titulo, cancellationToken);
        }
        catch (ExcecaoDominio excecao)
        {
            ModelState.AddModelError(
                nameof(CategoriaFormularioViewModel.Titulo),
                excecao.Message);

            return View(modelo);
        }

        TempData["Sucesso"] = "Categoria criada com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Exibe o formulário de edição de uma categoria.
    /// </summary>
    [HttpGet("{id:guid}/editar")]
    public async Task<IActionResult> Editar(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var categoria = await _categoriaServico.ObterAsync(
            id,
            cancellationToken);

        if (categoria is null)
        {
            return NotFound();
        }

        return View(new CategoriaFormularioViewModel
        {
            Id = categoria.Id,
            Titulo = categoria.Titulo
        });
    }

    /// <summary>
    /// Renomeia uma categoria.
    /// </summary>
    [HttpPost("{id:guid}/editar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        [FromRoute] Guid id,
        CategoriaFormularioViewModel modelo,
        CancellationToken cancellationToken)
    {
        modelo.Id = id;

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        try
        {
            var categoria = await _categoriaServico.RenomearAsync(
                id,
                modelo.Titulo,
                cancellationToken);

            if (categoria is null)
            {
                return NotFound();
            }
        }
        catch (ExcecaoDominio excecao)
        {
            ModelState.AddModelError(
                nameof(CategoriaFormularioViewModel.Titulo),
                excecao.Message);

            return View(modelo);
        }

        TempData["Sucesso"] = "Categoria atualizada com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Exibe a confirmação de exclusão de uma categoria.
    /// </summary>
    [HttpGet("{id:guid}/excluir")]
    public async Task<IActionResult> Excluir(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var categoria = await _categoriaServico.ObterParaExclusaoAsync(
            id,
            cancellationToken);

        if (categoria is null)
        {
            return NotFound();
        }

        return View(MapearExclusao(categoria));
    }

    /// <summary>
    /// Exclui uma categoria sem notas vinculadas.
    /// </summary>
    [HttpPost("{id:guid}/excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirConfirmado(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var resultado = await _categoriaServico.ExcluirAsync(
                id,
                cancellationToken);

            switch (resultado.Status)
            {
                case StatusExclusaoCategoria.NaoEncontrada:
                    return NotFound();

                case StatusExclusaoCategoria.PossuiNotas:
                    return RedirectToAction(nameof(Excluir), new { id });

                default:
                    TempData["Sucesso"] = "Categoria excluída com sucesso.";

                    return RedirectToAction(nameof(Index));
            }
        }
        catch (ExcecaoConflitoDominio)
        {
            return RedirectToAction(nameof(Excluir), new { id });
        }
    }

    private static CategoriaExclusaoViewModel MapearExclusao(
        CategoriaExclusaoDto categoria)
    {
        return new CategoriaExclusaoViewModel
        {
            Id = categoria.Id,
            Titulo = categoria.Titulo,
            QuantidadeNotas = categoria.QuantidadeNotas
        };
    }
}
