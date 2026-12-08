using System.Globalization;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Hospitales;

public class HospitalService(IHospitalRepositorio repositorio) : IHospitalService
{
    private static readonly StringComparer OrdenAlfabetico = StringComparer.Create(new CultureInfo("es-CO"), ignoreCase: true);

    public async Task<IReadOnlyList<HospitalDto>> ListarAsync(string? codigoDepartamento, bool soloConAntiveneno, CancellationToken ct)
    {
        var codigo = IHospitalService.EsCodigoDepartamento(codigoDepartamento) ? codigoDepartamento : null;
        var hospitales = await repositorio.ListarAsync(codigo, ct);
        return hospitales
            .Where(h => !soloConAntiveneno || h.Antivenenos.Count > 0)
            .OrderBy(h => h.Municipio?.Departamento?.Nombre, OrdenAlfabetico)
            .ThenBy(h => h.Nombre, OrdenAlfabetico)
            .Select(h => new HospitalDto(
                h.Id, h.Nombre,
                h.Municipio?.Nombre ?? h.CodigoMunicipio,
                h.Municipio?.Departamento?.Nombre ?? "",
                h.Direccion, h.Telefono, h.Horario, h.NivelAtencion,
                h.Antivenenos.Select(a => a.Tipo).Order().Select(NombreAntiveneno).ToList(),
                h.Latitud, h.Longitud))
            .ToList();
    }

    public async Task<IReadOnlyList<DepartamentoDto>> ListarDepartamentosAsync(CancellationToken ct) =>
        (await repositorio.ListarDepartamentosAsync(ct))
            .OrderBy(d => d.Nombre, OrdenAlfabetico)
            .Select(d => new DepartamentoDto(d.Codigo, d.Nombre))
            .ToList();

    public static string NombreAntiveneno(TipoAntiveneno tipo) => tipo switch
    {
        TipoAntiveneno.Polivalente => "Polivalente",
        TipoAntiveneno.Anticrotalico => "Anticrotálico",
        TipoAntiveneno.Anticoral => "Anticoral",
        TipoAntiveneno.Antiescorpionico => "Antiescorpiónico",
        TipoAntiveneno.Antiloxoscelico => "Antiloxoscélico",
        _ => tipo.ToString(),
    };
}
