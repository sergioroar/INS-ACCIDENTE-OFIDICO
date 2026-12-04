using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

/// <summary>Páginas de error. Conservan la plantilla con los botones de emergencia.</summary>
[Route("Error")]
public class ErrorController : Controller
{
    [Route("{codigo:int}")]
    public IActionResult Codigo(int codigo)
    {
        Response.StatusCode = codigo;
        return codigo == StatusCodes.Status404NotFound ? View("NoEncontrado", string.Empty) : View("Error");
    }

    [Route("")]
    public IActionResult Index()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View("Error");
    }
}
