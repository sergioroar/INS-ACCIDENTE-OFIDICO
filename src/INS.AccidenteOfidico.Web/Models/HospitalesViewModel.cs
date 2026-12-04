using INS.AccidenteOfidico.Aplicacion.Hospitales;

namespace INS.AccidenteOfidico.Web.Models;

public record HospitalesViewModel(
    IReadOnlyList<HospitalDto> Hospitales,
    IReadOnlyList<DepartamentoDto> Departamentos,
    string? DepartamentoSeleccionado,
    bool SoloConAntiveneno);
