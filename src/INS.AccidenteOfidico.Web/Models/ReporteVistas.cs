using INS.AccidenteOfidico.Aplicacion.Geografia;
using INS.AccidenteOfidico.Aplicacion.Reportes;

namespace INS.AccidenteOfidico.Web.Models;

public record ReporteNuevoVista(
    NuevoReporteDto Reporte,
    IReadOnlyList<OpcionDto> Departamentos,
    IReadOnlyList<OpcionDto> Municipios,
    IReadOnlyList<HospitalOpcionDto> Hospitales,
    DateOnly Hoy);
