using Microsoft.AspNetCore.Mvc;

namespace NoteKeeper.Web.Controllers;

/// <summary>
/// Controller responsável pelas páginas técnicas e pela página inicial provisória.
/// </summary>
public sealed class InicioController : Controller
{
    /// <summary>
    /// Exibe a página inicial provisória enquanto as funcionalidades de negócio não existem.
    /// </summary>
    public IActionResult Index()
    {
        return View();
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
