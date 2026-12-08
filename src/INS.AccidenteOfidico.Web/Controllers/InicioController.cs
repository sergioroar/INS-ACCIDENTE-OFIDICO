using INS.AccidenteOfidico.Aplicacion.Avisos;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public class InicioController(IAvisoService avisos, TimeProvider reloj) : ControladorBase
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await avisos.VigentesAsync(reloj.GetUtcNow(), ct));
}
