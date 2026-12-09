using INS.AccidenteOfidico.Aplicacion.Geografia;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers.Api;

/// <summary>Listas públicas para filtrar el formulario de reporte sin recargar la página.</summary>
[ApiController]
[Route("api/geografia")]
public class GeografiaApiController(IGeografiaService geografia) : ControllerBase
{
    [HttpGet("municipios/{departamento:length(2)}")]
    public Task<IReadOnlyList<OpcionDto>> Municipios(string departamento, CancellationToken ct) =>
        geografia.MunicipiosAsync(departamento, ct);

    [HttpGet("hospitales/{departamento:length(2)}")]
    public Task<IReadOnlyList<HospitalOpcionDto>> Hospitales(string departamento, CancellationToken ct) =>
        geografia.HospitalesAsync(departamento, ct);
}
