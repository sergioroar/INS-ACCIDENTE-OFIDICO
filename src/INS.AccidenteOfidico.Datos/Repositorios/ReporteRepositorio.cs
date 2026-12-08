using INS.AccidenteOfidico.Aplicacion.Reportes;
using INS.AccidenteOfidico.Dominio;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos.Repositorios;

public class ReporteRepositorio(AplicativoDbContext db) : IReporteRepositorio
{
    // 2601 y 2627: violación de índice único o de llave única en SQL Server.
    private static readonly int[] ErroresDuplicado = [2601, 2627];

    public Task<ReporteExistente?> BuscarPorIdClienteAsync(Guid idCliente, CancellationToken ct) =>
        db.Reportes.AsNoTracking()
            .Where(r => r.IdCliente == idCliente)
            .Select(r => new ReporteExistente(r.Id, r.IdReportante, r.Estado))
            .FirstOrDefaultAsync(ct);

    public Task<string?> DepartamentoDeMunicipioAsync(string codigoMunicipio, CancellationToken ct) =>
        db.Municipios.AsNoTracking()
            .Where(m => m.Codigo == codigoMunicipio)
            .Select(m => (string?)m.CodigoDepartamento)
            .FirstOrDefaultAsync(ct);

    public Task<bool> HospitalExisteAsync(int id, CancellationToken ct) =>
        db.Hospitales.AnyAsync(h => h.Id == id, ct);

    public async Task<int?> AgregarAsync(Reporte reporte, CancellationToken ct)
    {
        db.Reportes.Add(reporte);
        try
        {
            await db.SaveChangesAsync(ct);
            return reporte.Id;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && ErroresDuplicado.Contains(sql.Number))
        {
            db.Entry(reporte).State = EntityState.Detached;
            return null;
        }
    }

    public async Task<IReadOnlyList<ReporteResumenDto>> DelReportanteAsync(int idReportante, CancellationToken ct) =>
        await db.Reportes.AsNoTracking()
            .Where(r => r.IdReportante == idReportante)
            .OrderByDescending(r => r.FechaRecepcion)
            .Select(r => new ReporteResumenDto(r.Id, r.FechaIncidente, r.TipoAnimal, r.Estado))
            .ToListAsync(ct);
}
