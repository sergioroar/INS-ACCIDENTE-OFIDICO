using System.Text.Json;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Contenido;

public class ContenidoService(IContenidoRepositorio repositorio) : IContenidoService
{
    public const string ClavePrimerosAuxilios = "primeros-auxilios";
    public const string ClavePrevencion = "prevencion";
    public const string ClaveGuiaReporte = "guia-reporte";

    public async Task<PrimerosAuxiliosDto> PrimerosAuxiliosAsync(CancellationToken ct)
    {
        var pagina = await ObtenerAsync(ClavePrimerosAuxilios, ct);
        using var doc = JsonDocument.Parse(pagina.Json);
        var r = doc.RootElement;
        return new PrimerosAuxiliosDto(
            r.GetProperty("mensaje").GetString() ?? "",
            r.GetProperty("pasos").EnumerateArray().Select(p => new PasoDto(p[0].GetString() ?? "", p[1].GetString() ?? "")).ToList(),
            Lista(r, "hacer"),
            Lista(r, "noHacer"),
            Lista(r, "sintomasLocales"),
            Lista(r, "sintomasSistemicos"),
            pagina.PendienteValidacion);
    }

    public async Task<PrevencionDto> PrevencionAsync(CancellationToken ct)
    {
        var pagina = await ObtenerAsync(ClavePrevencion, ct);
        using var doc = JsonDocument.Parse(pagina.Json);
        var r = doc.RootElement;
        return new PrevencionDto(
            Lista(r, "destacado"),
            Ambito(r.GetProperty("campo")),
            Ambito(r.GetProperty("hogar")),
            r.GetProperty("recuerde").GetString() ?? "",
            pagina.PendienteValidacion);
    }

    public async Task<IReadOnlyList<PasoDto>> GuiaReporteAsync(CancellationToken ct)
    {
        var pagina = await ObtenerAsync(ClaveGuiaReporte, ct);
        using var doc = JsonDocument.Parse(pagina.Json);
        return doc.RootElement.EnumerateArray()
            .Select(p => new PasoDto(p.GetProperty("titulo").GetString() ?? "", p.GetProperty("texto").GetString() ?? ""))
            .ToList();
    }

    private async Task<ContenidoPagina> ObtenerAsync(string clave, CancellationToken ct) =>
        await repositorio.ObtenerPaginaAsync(clave, ct)
        ?? throw new InvalidOperationException($"No existe el contenido de la página '{clave}'. Revise la carga de la semilla.");

    private static List<string> Lista(JsonElement e, string propiedad) =>
        e.TryGetProperty(propiedad, out var lista)
            ? lista.EnumerateArray().Select(x => x.GetString() ?? "").ToList()
            : [];

    private static AmbitoPrevencionDto Ambito(JsonElement e) => new(
        e.GetProperty("titulo").GetString() ?? "",
        e.GetProperty("descripcion").GetString() ?? "",
        e.GetProperty("grupos").EnumerateArray()
            .Select(g => new GrupoMedidasDto(g[0].GetString() ?? "", g[1].EnumerateArray().Select(m => m.GetString() ?? "").ToList()))
            .ToList());
}
