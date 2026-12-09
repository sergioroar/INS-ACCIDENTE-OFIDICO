using INS.AccidenteOfidico.Aplicacion.Geografia;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos.Repositorios;

public class GeografiaRepositorio(AplicativoDbContext db) : IGeografiaRepositorio
{
    public async Task<IReadOnlyList<OpcionDto>> DepartamentosAsync(CancellationToken ct) =>
        await db.Departamentos.AsNoTracking().Select(d => new OpcionDto(d.Codigo, d.Nombre)).ToListAsync(ct);

    public async Task<IReadOnlyList<OpcionDto>> MunicipiosAsync(string codigoDepartamento, CancellationToken ct) =>
        await db.Municipios.AsNoTracking()
            .Where(m => m.CodigoDepartamento == codigoDepartamento)
            .Select(m => new OpcionDto(m.Codigo, m.Nombre))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<HospitalOpcionDto>> HospitalesAsync(string codigoDepartamento, CancellationToken ct) =>
        await db.Hospitales.AsNoTracking()
            .Where(h => h.Municipio!.CodigoDepartamento == codigoDepartamento)
            .Select(h => new HospitalOpcionDto(h.Id, h.Nombre, h.Municipio!.Nombre))
            .ToListAsync(ct);
}
