using INS.AccidenteOfidico.Aplicacion.Hospitales;
using INS.AccidenteOfidico.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public class HospitalesController(IHospitalService hospitales) : Controller
{
    public async Task<IActionResult> Index(string? departamento, bool antiveneno, CancellationToken ct)
    {
        var codigo = IHospitalService.EsCodigoDepartamento(departamento) ? departamento : null;
        var modelo = new HospitalesViewModel(
            await hospitales.ListarAsync(codigo, antiveneno, ct),
            await hospitales.ListarDepartamentosAsync(ct),
            codigo,
            antiveneno);
        return View(modelo);
    }
}
