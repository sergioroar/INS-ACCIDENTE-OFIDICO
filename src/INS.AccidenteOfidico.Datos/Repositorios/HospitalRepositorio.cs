using INS.AccidenteOfidico.Aplicacion.Hospitales;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos.Repositorios;

public class HospitalRepositorio(AplicativoDbContext db) : IHospitalRepositorio
{
    public async Task<IReadOnlyList<Hospital>> ListarAsync(string? codigoDepartamento, CancellationToken ct)
    {
        var consulta = db.Hospitales.AsNoTracking()
            .Include(h => h.Municipio).ThenInclude(m => m!.Departamento)
            .Include(h => h.Antivenenos)
            .AsSplitQuery();
        if (codigoDepartamento is not null)
            consulta = consulta.Where(h => h.Municipio!.CodigoDepartamento == codigoDepartamento);
        return await consulta.ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Departamento>> ListarDepartamentosAsync(CancellationToken ct) =>
        await db.Departamentos.AsNoTracking().ToListAsync(ct);
}
