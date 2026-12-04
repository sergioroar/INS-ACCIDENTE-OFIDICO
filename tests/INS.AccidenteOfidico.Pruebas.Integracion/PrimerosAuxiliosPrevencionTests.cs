namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class PrimerosAuxiliosPrevencionTests
{
    private readonly FabricaAplicativo _fabrica;

    public PrimerosAuxiliosPrevencionTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-07
    public async Task PrimerosAuxilios_muestra_cuatro_pasos_y_listas()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/PrimerosAuxilios"));
        Assert.Equal(4, doc.QuerySelectorAll(".paso").Length);
        Assert.Equal(8, doc.QuerySelectorAll(".lista-hacer li").Length);
        Assert.Equal(8, doc.QuerySelectorAll(".lista-no-hacer li").Length);
        Assert.Equal(5, doc.QuerySelectorAll(".sintomas-locales li").Length);
        Assert.Equal(5, doc.QuerySelectorAll(".sintomas-sistemicos li").Length);
        Assert.Contains("NO hacer torniquetes ni ligaduras", doc.Body!.TextContent);
        Assert.Contains("Contenido en validación por el INS", doc.Body.TextContent);
    }

    [Fact] // HU-08
    public async Task Prevencion_muestra_campo_y_hogar()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/Prevencion"));
        var texto = doc.Body!.TextContent;
        Assert.Contains("En el campo y zonas rurales", texto);
        Assert.Contains("En el hogar", texto);
        Assert.Contains("Las serpientes NO atacan, se defienden", texto);
        Assert.Equal(7, doc.QuerySelectorAll(".grupo-medidas").Length);
    }
}
