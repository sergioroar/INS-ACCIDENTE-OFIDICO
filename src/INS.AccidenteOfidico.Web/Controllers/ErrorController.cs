using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

/// <summary>Páginas de error. Conservan la plantilla con los botones de emergencia.</summary>
[Route("Error")]
public class ErrorController : Controller
{
    [Route("{codigo:int}")]
    public IActionResult Codigo(int codigo)
    {
        // Solo códigos de error reales; cualquier otro valor se trata como 404.
        if (codigo is < 400 or > 599) codigo = StatusCodes.Status404NotFound;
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
