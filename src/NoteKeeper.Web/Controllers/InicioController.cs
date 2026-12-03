using Microsoft.AspNetCore.Mvc;

namespace NoteKeeper.Web.Controllers;

/// <summary>
/// Controller responsável pelas páginas técnicas e pela página inicial provisória.
/// </summary>
public sealed class InicioController : Controller
{
    /// <summary>
    /// Redireciona a página inicial para a listagem de notas.
    /// </summary>
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Notas");
    }

    /// <summary>
    /// Exibe a página genérica de erro, sem detalhes internos.
    /// </summary>
    [Route("erro")]
    public IActionResult Erro()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;

        return View();
    }
}
