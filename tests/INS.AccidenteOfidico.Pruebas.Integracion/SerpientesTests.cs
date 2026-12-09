using System.Net;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class SerpientesTests
{
    private readonly FabricaAplicativo _fabrica;

    public SerpientesTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-03
    public async Task Catalogo_muestra_seis_especies_y_cinco_niveles()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/Serpientes"));
        Assert.Equal(6, doc.QuerySelectorAll(".tarjeta-especie").Length);
        var niveles = doc.QuerySelectorAll(".definicion-nivel").Select(n => n.TextContent).ToArray();
        Assert.Equal(5, niveles.Length);
        Assert.Contains("Muerden frecuentemente, envenenamiento grave y potencialmente mortal", niveles[0]);
        Assert.Contains("Sin mordeduras ni envenenamientos documentados", niveles[4]);
    }

    [Fact] // HU-03, Foco de revisión 1
    public async Task Catalogo_filtra_por_nivel_y_busqueda()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/Serpientes?nivel=G1&q=CASCABEL"));
        var tarjetas = doc.QuerySelectorAll(".tarjeta-especie");
        Assert.Single(tarjetas);
        Assert.Contains("Crotalus durissus", tarjetas[0].TextContent);
    }

    [Fact] // HU-04
    public async Task Ficha_muestra_las_tres_pestanas()
    {
        var id = await IdAsync("bothrops-asper");
        var html = await (await _fabrica.CreateClient().GetAsync($"/Serpientes/Detalle/{id}")).Content.ReadAsStringAsync();
        foreach (var texto in new[] { "General", "Hábitat", "Seguridad", "Hemotóxico", "Antiveneno polivalente INS" })
            Assert.Contains(texto, html);
    }

    [Theory] // HU-04, Foco de revisión 2
    [InlineData("/Serpientes/Detalle/999", true)]
    [InlineData("/Serpientes/Detalle/abc", false)]
    public async Task Ficha_inexistente_responde_404(string ruta, bool mensajeDeEspecie)
    {
        var respuesta = await _fabrica.CreateClient().GetAsync(ruta);
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.NotNull(doc.QuerySelector("a[href='tel:123']"));
        if (mensajeDeEspecie) Assert.Contains("No encontramos esa especie", doc.Body!.TextContent);
    }

    [Fact] // HU-14, Foco de revisión 5
    public async Task Contenido_pendiente_muestra_aviso()
    {
        var html = await (await _fabrica.CreateClient().GetAsync("/Serpientes")).Content.ReadAsStringAsync();
        Assert.Contains("Contenido en validación por el INS", html);
    }

    private async Task<int> IdAsync(string slug)
    {
        await using var db = _fabrica.CrearDbContext();
        return await db.Especies.Where(e => e.Slug == slug).Select(e => e.Id).SingleAsync();
    }

    [Fact] // HU-03, plan 2b tarea 2: una búsqueda sin resultados conserva el filtro para corregirla
    public async Task Busqueda_sin_resultados_conserva_filtros()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/Serpientes?q=zzzz"));
        Assert.NotNull(doc.QuerySelector(".catalogo__vacio"));
        Assert.Equal("zzzz", doc.QuerySelector("form.filtro input#q")!.GetAttribute("value"));
    }
}
