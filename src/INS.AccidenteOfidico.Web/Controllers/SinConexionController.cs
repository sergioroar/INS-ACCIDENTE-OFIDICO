using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

/// <summary>Página que el service worker muestra cuando no hay señal ni copia guardada de la página pedida.</summary>
public class SinConexionController : Controller
{
    public IActionResult Index() => View();
}
