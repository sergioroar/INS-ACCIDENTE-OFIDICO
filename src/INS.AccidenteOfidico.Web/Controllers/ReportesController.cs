using INS.AccidenteOfidico.Aplicacion.Geografia;
using INS.AccidenteOfidico.Aplicacion.Reportes;
using INS.AccidenteOfidico.Datos.Identidad;
using INS.AccidenteOfidico.Dominio;
using INS.AccidenteOfidico.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

[Authorize]
public class ReportesController(IReporteService reportes, IGeografiaService geografia, UserManager<Usuario> usuarios, TimeProvider reloj)
    : ControladorBase
{
    private int IdUsuario => int.Parse(usuarios.GetUserId(User)!);

    /// <summary>Mis reportes (HU-22).</summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) => View(await reportes.MisReportesAsync(IdUsuario, ct));

    /// <summary>
    /// Formulario. Sin JavaScript, los botones "Mostrar preguntas" y "Cargar municipios" lo recargan por GET
    /// con lo ya escrito en la URL; <paramref name="tipo"/> y <paramref name="departamento"/> sirven para enlaces directos.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Nuevo([FromQuery] NuevoReporteDto? borrador, TipoAnimal? tipo, string? departamento, CancellationToken ct)
    {
        ModelState.Clear();
        borrador ??= new NuevoReporteDto();
        var hoy = FechaBogota.Hoy(reloj);
        var dto = borrador with
        {
            IdCliente = borrador.IdCliente == Guid.Empty ? Guid.NewGuid() : borrador.IdCliente,
            TipoAnimal = tipo ?? borrador.TipoAnimal,
            CodigoDepartamento = departamento ?? borrador.CodigoDepartamento,
            FechaIncidente = borrador.FechaIncidente ?? hoy,
        };
        return View(await VistaAsync(dto, hoy, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Nuevo(NuevoReporteDto reporte, CancellationToken ct)
    {
        var resultado = await reportes.RegistrarAsync(reporte, IdUsuario, ct);
        if (resultado.Exito)
            return Redirect($"/Reportes/Recibido/{resultado.NumeroReporte}");

        ModelState.Clear();
        foreach (var (campo, mensaje) in resultado.Errores)
            ModelState.AddModelError(campo, mensaje);
        return View(await VistaAsync(reporte, FechaBogota.Hoy(reloj), ct));
    }

    [HttpGet("/Reportes/Recibido/{numero:int}")]
    public async Task<IActionResult> Recibido(int numero, CancellationToken ct)
    {
        var reporte = (await reportes.MisReportesAsync(IdUsuario, ct)).FirstOrDefault(r => r.Numero == numero);
        return reporte is null ? NoEncontrado("No encontramos ese reporte entre los tuyos.") : View(reporte);
    }

    private async Task<ReporteNuevoVista> VistaAsync(NuevoReporteDto dto, DateOnly hoy, CancellationToken ct)
    {
        var departamento = dto.CodigoDepartamento;
        return new ReporteNuevoVista(
            dto,
            await geografia.DepartamentosAsync(ct),
            string.IsNullOrWhiteSpace(departamento) ? [] : await geografia.MunicipiosAsync(departamento, ct),
            string.IsNullOrWhiteSpace(departamento) ? [] : await geografia.HospitalesAsync(departamento, ct),
            hoy);
    }
}
