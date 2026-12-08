using INS.AccidenteOfidico.Aplicacion.Ayuda;
using INS.AccidenteOfidico.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public class CentroEducativoController(IAyudaService ayuda) : ControladorBase
{
    public async Task<IActionResult> Index(string? pestana, CancellationToken ct)
    {
        var actual = pestana == "cuestionarios" ? "cuestionarios" : "articulos";
        var modelo = new CentroEducativoViewModel(
            actual,
            actual == "articulos" ? await ayuda.ArticulosAsync(ct) : [],
            actual == "cuestionarios" ? await ayuda.CuestionariosAsync(ct) : []);
        return View(modelo);
    }

    [HttpGet("CentroEducativo/Articulo/{slug}")]
    public async Task<IActionResult> Articulo(string slug, CancellationToken ct)
    {
        var articulo = await ayuda.ArticuloAsync(slug, ct);
        return articulo is null ? NoEncontrado("No encontramos ese artículo") : View(articulo);
    }

    [HttpGet("CentroEducativo/Cuestionario/{id:int}")]
    public async Task<IActionResult> Cuestionario(int id, CancellationToken ct)
    {
        var cuestionario = await ayuda.CuestionarioAsync(id, ct);
        return cuestionario is null ? NoEncontrado("No encontramos ese cuestionario") : View(cuestionario);
    }

    [HttpPost("CentroEducativo/Cuestionario/{id:int}")]
    public async Task<IActionResult> Cuestionario(int id, Dictionary<int, char>? respuestas, CancellationToken ct)
    {
        var resultado = await ayuda.CalificarAsync(id, respuestas ?? [], ct);
        return resultado is null ? NoEncontrado("No encontramos ese cuestionario") : View("Resultado", resultado);
    }
}
