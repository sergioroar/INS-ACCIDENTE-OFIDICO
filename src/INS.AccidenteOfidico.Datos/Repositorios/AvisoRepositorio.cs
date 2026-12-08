using INS.AccidenteOfidico.Aplicacion.Avisos;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos.Repositorios;

public class AvisoRepositorio(AplicativoDbContext db) : IAvisoRepositorio
{
    public async Task<IReadOnlyList<(Aviso Aviso, string? Departamento)>> ListarAsync(CancellationToken ct)
    {
        var filas = await (
            from a in db.Avisos.AsNoTracking()
            join d in db.Departamentos.AsNoTracking() on a.CodigoDepartamento equals d.Codigo into ds
            from d in ds.DefaultIfEmpty()
            select new { Aviso = a, Departamento = d == null ? null : d.Nombre })
            .ToListAsync(ct);
        return filas.Select(f => (f.Aviso, (string?)f.Departamento)).ToList();
    }
}
