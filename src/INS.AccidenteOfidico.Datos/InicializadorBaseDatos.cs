using INS.AccidenteOfidico.Datos.Semilla;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos;

/// <summary>Aplica las migraciones pendientes y carga la semilla (idempotente). Lo usan las pruebas y el despliegue.</summary>
public static class InicializadorBaseDatos
{
    public static async Task InicializarAsync(AplicativoDbContext db, string rutaSemilla, CancellationToken ct)
    {
        await db.Database.MigrateAsync(ct);
        await CargadorSemilla.CargarAsync(db, rutaSemilla, ct);
    }
}
