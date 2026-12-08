using INS.AccidenteOfidico.Aplicacion.Contenido;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public class PrevencionController(IContenidoService contenido) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await contenido.PrevencionAsync(ct));
}
