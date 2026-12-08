using System.Globalization;

namespace INS.AccidenteOfidico.Aplicacion.Geografia;

public record OpcionDto(string Codigo, string Nombre);

public record HospitalOpcionDto(int Id, string Nombre, string Municipio);

public interface IGeografiaRepositorio
{
    Task<IReadOnlyList<OpcionDto>> DepartamentosAsync(CancellationToken ct);
    Task<IReadOnlyList<OpcionDto>> MunicipiosAsync(string codigoDepartamento, CancellationToken ct);
    Task<IReadOnlyList<HospitalOpcionDto>> HospitalesAsync(string codigoDepartamento, CancellationToken ct);
}

public interface IGeografiaService
{
    Task<IReadOnlyList<OpcionDto>> DepartamentosAsync(CancellationToken ct);
    Task<IReadOnlyList<OpcionDto>> MunicipiosAsync(string codigoDepartamento, CancellationToken ct);
    Task<IReadOnlyList<HospitalOpcionDto>> HospitalesAsync(string codigoDepartamento, CancellationToken ct);
}

/// <summary>Listas para los selectores del formulario, en orden alfabético del español.</summary>
public class GeografiaService(IGeografiaRepositorio repositorio) : IGeografiaService
{
    private static readonly StringComparer Espanol = StringComparer.Create(new CultureInfo("es-CO"), CompareOptions.IgnoreCase);

    public async Task<IReadOnlyList<OpcionDto>> DepartamentosAsync(CancellationToken ct) =>
        (await repositorio.DepartamentosAsync(ct)).OrderBy(d => d.Nombre, Espanol).ToList();

    public async Task<IReadOnlyList<OpcionDto>> MunicipiosAsync(string codigoDepartamento, CancellationToken ct) =>
        (await repositorio.MunicipiosAsync(codigoDepartamento, ct)).OrderBy(m => m.Nombre, Espanol).ToList();

    public async Task<IReadOnlyList<HospitalOpcionDto>> HospitalesAsync(string codigoDepartamento, CancellationToken ct) =>
        (await repositorio.HospitalesAsync(codigoDepartamento, ct)).OrderBy(h => h.Nombre, Espanol).ToList();
}
