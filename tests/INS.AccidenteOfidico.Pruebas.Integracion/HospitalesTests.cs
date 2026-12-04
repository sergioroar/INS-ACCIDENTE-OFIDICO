using System.Net;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class HospitalesTests
{
    private readonly FabricaAplicativo _fabrica;

    public HospitalesTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-08
    public async Task Hospitales_lista_ocho_y_cuenta()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/Hospitales"));
        Assert.Equal(8, doc.QuerySelectorAll(".tarjeta-hospital").Length);
        Assert.Contains("8 hospitales encontrados", doc.Body!.TextContent);
        Assert.Equal(34, doc.QuerySelectorAll("select#departamento option").Length);
        Assert.Contains("Contenido en validación por el INS", doc.Body.TextContent);
    }

    [Fact] // HU-08
    public async Task Filtro_por_departamento_cordoba()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/Hospitales?departamento=23&antiveneno=true"));
        var tarjetas = doc.QuerySelectorAll(".tarjeta-hospital");
        Assert.Equal(2, tarjetas.Length);
        Assert.All(tarjetas, t => Assert.Contains("Montería", t.TextContent));
        Assert.Contains("2 hospitales encontrados", doc.Body!.TextContent);
        Assert.NotNull(doc.QuerySelector("select#departamento option[value='23'][selected]"));
    }

    [Fact] // HU-08
    public async Task Tarjetas_muestran_antivenenos_y_nivel()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/Hospitales?departamento=05"));
        var tarjeta = Assert.Single(doc.QuerySelectorAll(".tarjeta-hospital"));
        Assert.Contains("Hospital Universitario San Vicente Fundación", tarjeta.TextContent);
        Assert.Contains("Medellín, Antioquia", tarjeta.TextContent);
        Assert.Contains("Anticoral", tarjeta.TextContent);
        Assert.Contains("Anticrotálico", tarjeta.TextContent);
    }

    [Theory] // HU-08, Foco de revisión 2
    [InlineData("/Hospitales?departamento=27")]
    [InlineData("/Hospitales?departamento=xx")]
    public async Task Departamento_sin_hospitales_muestra_mensaje(string ruta)
    {
        var respuesta = await _fabrica.CreateClient().GetAsync(ruta);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        if (ruta.EndsWith("27"))
        {
            Assert.Contains("No hay hospitales registrados en este departamento", doc.Body!.TextContent);
            Assert.Empty(doc.QuerySelectorAll(".tarjeta-hospital"));
        }
        else
        {
            Assert.Equal(8, doc.QuerySelectorAll(".tarjeta-hospital").Length);
        }
        Assert.NotNull(doc.QuerySelector("a[href='tel:123']"));
    }
}
