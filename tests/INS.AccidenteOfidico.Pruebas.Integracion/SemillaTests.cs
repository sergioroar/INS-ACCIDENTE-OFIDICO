using INS.AccidenteOfidico.Datos;
using INS.AccidenteOfidico.Datos.Semilla;
using INS.AccidenteOfidico.Dominio;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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

    [Fact] // HU-14, plan 2b tarea 3: cada especie de la semilla tiene imagen servida desde wwwroot y su crédito
    public async Task Imagenes_de_la_semilla_existen_en_wwwroot()
    {
        await using var db = _fabrica.CrearDbContext();
        var raiz = _fabrica.Services.GetRequiredService<IWebHostEnvironment>().WebRootFileProvider;
        foreach (var e in await db.Especies.ToListAsync())
        {
            Assert.False(string.IsNullOrWhiteSpace(e.Imagen), e.NombreCientifico);
            Assert.True(raiz.GetFileInfo(e.Imagen!).Exists, e.Imagen);
            Assert.Contains("CC BY-NC-ND 4.0", e.CreditoImagen);
        }
    }

    [Fact] // HU-14, plan 2b tarea 3: una base cargada antes de las ilustraciones las recibe sin perder lo demás
    public async Task Semilla_completa_imagenes_en_bases_cargadas_antes()
    {
        await using (var db = _fabrica.CrearDbContext())
        {
            var asper = await db.Especies.SingleAsync(e => e.Slug == "bothrops-asper");
            asper.Imagen = null;
            asper.CreditoImagen = null;
            await db.SaveChangesAsync();
            await CargadorSemilla.CargarAsync(db, _fabrica.RutaSemilla, default);
        }
        await using var otra = _fabrica.CrearDbContext();
        var e = await otra.Especies.SingleAsync(e => e.Slug == "bothrops-asper");
        Assert.Equal("/img/especies/bothrops-asper-400.webp", e.Imagen);
        Assert.StartsWith("Ilustración: Óscar A. Ramírez Ruiz", e.CreditoImagen);
        Assert.Equal(6, await otra.Especies.CountAsync());
    }
}
