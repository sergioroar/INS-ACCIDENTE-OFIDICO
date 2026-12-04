using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public abstract class ControladorBase : Controller
{
    /// <summary>Página 404 con la plantilla completa (emergencias incluidas) y el mensaje dado.</summary>
    protected ViewResult NoEncontrado(string mensaje)
    {
        var vista = View("NoEncontrado", mensaje);
        vista.StatusCode = StatusCodes.Status404NotFound;
        return vista;
    }
}
