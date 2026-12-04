using INS.AccidenteOfidico.Aplicacion.Ayuda;
using INS.AccidenteOfidico.Aplicacion.Contenido;
using INS.AccidenteOfidico.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public class CentroAyudaController(IAyudaService ayuda, IContenidoService contenido) : ControladorBase
{
    public async Task<IActionResult> Index(string? pestana, string? q, CancellationToken ct)
    {
        // Una pestaña desconocida cae en el glosario.
        var actual = CentroAyudaViewModel.Pestanas.Any(p => p.Clave == pestana) ? pestana! : "glosario";
        var modelo = new CentroAyudaViewModel(
            actual,
            q,
            actual == "glosario" ? await ayuda.GlosarioAsync(q, null, ct) : [],
            actual == "preguntas" ? await ayuda.PreguntasAsync(q, ct) : [],
            actual == "guia" ? await contenido.GuiaReporteAsync(ct) : []);
        return View(modelo);
    }
}
