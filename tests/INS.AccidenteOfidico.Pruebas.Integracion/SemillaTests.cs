using INS.AccidenteOfidico.Datos;
using INS.AccidenteOfidico.Datos.Semilla;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class SemillaTests
{
    private readonly FabricaAplicativo _fabrica;

    public SemillaTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-14
    public async Task Semilla_carga_los_conteos_del_prototipo()
    {
        await using var db = _fabrica.CrearDbContext();
        Assert.Equal(33, await db.Departamentos.CountAsync());
        Assert.Equal(1123, await db.Municipios.CountAsync());
        Assert.Equal(6, await db.Especies.CountAsync(e => e.Grupo == GrupoAnimal.Serpiente));
        Assert.Equal(0, await db.Especies.CountAsync(e => e.Grupo == GrupoAnimal.Escorpion));
        Assert.Equal(8, await db.Hospitales.CountAsync());
        Assert.Equal(13, await db.PreguntasFrecuentes.CountAsync());
        Assert.Equal(5, await db.Articulos.CountAsync());
        Assert.Equal(3, await db.Cuestionarios.CountAsync());
        Assert.Equal(["guia-reporte", "prevencion", "primeros-auxilios"], await db.ContenidosPagina.OrderBy(c => c.Clave).Select(c => c.Clave).ToListAsync());
        Assert.True(await db.Especies.AllAsync(e => e.PendienteValidacion));
    }

    [Fact] // HU-14
    public async Task Semilla_es_idempotente()
    {
        await using var db = _fabrica.CrearDbContext();
        await CargadorSemilla.CargarAsync(db, _fabrica.RutaSemilla, default);
        Assert.Equal(6, await db.Especies.CountAsync());
    }
}
