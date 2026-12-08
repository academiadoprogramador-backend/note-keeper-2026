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

    /// <summary>
    /// Exibe a página amigável correspondente ao status HTTP informado.
    /// </summary>
    [Route("erro/{statusCode:int}")]
    public IActionResult Erro(int statusCode)
    {
        Response.StatusCode = statusCode;

        if (statusCode == StatusCodes.Status404NotFound)
        {
            return View("NaoEncontrado");
        }

        return View("Erro");
    }
}
