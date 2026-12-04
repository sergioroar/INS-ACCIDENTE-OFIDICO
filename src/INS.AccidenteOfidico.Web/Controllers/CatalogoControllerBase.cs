using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Dominio;
using INS.AccidenteOfidico.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

/// <summary>Comportamiento común de los catálogos públicos.</summary>
public abstract class CatalogoControllerBase(ICatalogoService catalogo) : Controller
{
    protected ICatalogoService Catalogo => catalogo;

    /// <summary>Página 404 con la plantilla completa y el mensaje dado.</summary>
    protected ViewResult NoEncontrado(string mensaje)
    {
        var vista = View("NoEncontrado", mensaje);
        vista.StatusCode = StatusCodes.Status404NotFound;
        return vista;
    }

    protected async Task<IActionResult> CatalogoAsync(
        GrupoAnimal grupo, string titulo, string introduccion, string mensajeVacio,
        string? nivel, string? q, CancellationToken ct)
    {
        var niveles = await catalogo.ListarNivelesAsync(grupo, ct);
        // Un nivel inválido o de otro grupo se ignora: se muestran todas las especies.
        NivelRiesgo? filtro = Enum.TryParse<NivelRiesgo>(nivel, ignoreCase: true, out var n)
            && !int.TryParse(nivel, out _)
            && niveles.Any(d => d.Nivel == n) ? n : null;
        var especies = await catalogo.ListarAsync(grupo, filtro, q, ct);
        var modelo = new CatalogoViewModel(grupo, titulo, introduccion, ControllerContext.ActionDescriptor.ControllerName,
            mensajeVacio, niveles, especies, filtro, q);
        return View("_Catalogo", modelo);
    }
}
