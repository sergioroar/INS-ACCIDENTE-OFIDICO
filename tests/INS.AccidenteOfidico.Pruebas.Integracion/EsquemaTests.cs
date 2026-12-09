using INS.AccidenteOfidico.Datos.Identidad;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class EsquemaTests
{
    private readonly FabricaAplicativo _fabrica;

    public EsquemaTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-16, HU-18
    public async Task Tablas_de_identidad_existen()
    {
        await using var db = _fabrica.CrearDbContext();
        var tablas = await db.Database
            .SqlQueryRaw<string>("SELECT TABLE_NAME AS [Value] FROM INFORMATION_SCHEMA.TABLES")
            .ToListAsync();
        string[] esperadas =
        [
            "AspNetUsers", "ConsentimientoDatos", "Reporte",
            "ReporteSerpiente", "ReporteEscorpion", "ReporteArana", "ReporteOtro",
        ];
        Assert.All(esperadas, t => Assert.Contains(t, tablas));
    }

    [Fact] // HU-21, Foco de revisión 1
    public async Task Indice_unico_en_IdCliente()
    {
        await using var db = _fabrica.CrearDbContext();
        var usuario = new Usuario { UserName = "3000000001", Nombre = "Prueba esquema" };
        db.Users.Add(usuario);
        await db.SaveChangesAsync();

        var idCliente = Guid.NewGuid();
        db.Reportes.Add(NuevoReporte(idCliente, usuario.Id));
        await db.SaveChangesAsync();

        await using var otro = _fabrica.CrearDbContext();
        otro.Reportes.Add(NuevoReporte(idCliente, usuario.Id));
        await Assert.ThrowsAsync<DbUpdateException>(() => otro.SaveChangesAsync());
    }

    [Fact] // HU-19
    public async Task Detalle_de_serpiente_se_guarda_en_su_tabla()
    {
        await using var db = _fabrica.CrearDbContext();
        var usuario = new Usuario { UserName = "3000000002", Nombre = "Prueba detalle" };
        db.Users.Add(usuario);
        await db.SaveChangesAsync();

        var reporte = NuevoReporte(Guid.NewGuid(), usuario.Id);
        reporte.Serpiente = new ReporteSerpiente { ColorPatron = "Café con rombos", Tamano = TamanoSerpiente.De30a100, GrupoDeclarado = NivelRiesgo.G1 };
        db.Reportes.Add(reporte);
        await db.SaveChangesAsync();

        await using var lectura = _fabrica.CrearDbContext();
        var leido = await lectura.Reportes.SingleAsync(r => r.Id == reporte.Id);
        Assert.Equal(TamanoSerpiente.De30a100, leido.Serpiente?.Tamano);
        Assert.Null(leido.Escorpion);
    }

    private static Reporte NuevoReporte(Guid idCliente, int idReportante) => new()
    {
        IdCliente = idCliente,
        TipoAnimal = TipoAnimal.Serpiente,
        FechaIncidente = new DateOnly(2026, 12, 1),
        CodigoDepartamento = "68",
        CodigoMunicipio = "68689",
        Gravedad = Gravedad.Moderado,
        Estado = EstadoReporte.Recibido,
        IdReportante = idReportante,
        FechaRecepcion = DateTimeOffset.UtcNow,
    };
}
