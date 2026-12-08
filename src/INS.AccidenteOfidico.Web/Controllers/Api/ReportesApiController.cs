using System.Text.Json;
using INS.AccidenteOfidico.Aplicacion.Reportes;
using INS.AccidenteOfidico.Datos.Identidad;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace INS.AccidenteOfidico.Web.Controllers.Api;

/// <summary>
/// Sincronización de los reportes guardados en el teléfono sin conexión (HU-21).
/// El filtro global de antifalsificación exige la cabecera RequestVerificationToken.
/// </summary>
[ApiController]
[Authorize]
public class ReportesApiController(IReporteService reportes, UserManager<Usuario> usuarios, IAntiforgery antifalsificacion) : ControllerBase
{
    public record RespuestaSincronizacion(int Numero, string Estado);

    [HttpGet("/api/antifalsificacion")]
    public IActionResult Token() => Ok(new { token = antifalsificacion.GetAndStoreTokens(HttpContext).RequestToken });

    [HttpPost("/api/reportes/sincronizar")]
    public async Task<IActionResult> Sincronizar(NuevoReporteDto reporte, CancellationToken ct)
    {
        var resultado = await reportes.RegistrarAsync(reporte, int.Parse(usuarios.GetUserId(User)!), ct);
        if (!resultado.Exito)
        {
            var problemas = new ModelStateDictionary();
            foreach (var (campo, mensaje) in resultado.Errores)
                problemas.AddModelError(Camello(campo), mensaje);
            return ValidationProblem(problemas);
        }

        var cuerpo = new RespuestaSincronizacion(resultado.NumeroReporte!.Value, resultado.Estado!.Value.ToString());
        return resultado.YaExistia
            ? Ok(cuerpo)
            : Created($"/Reportes/Recibido/{cuerpo.Numero}", cuerpo);
    }

    /// <summary>"Otro.DescripcionAnimal" pasa a "otro.descripcionAnimal", como las propiedades del JSON.</summary>
    private static string Camello(string campo) =>
        string.Join('.', campo.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
