using System.Net;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class HumoTests
{
    private readonly FabricaAplicativo _fabrica;

    public HumoTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-01, RNF-12
    public async Task Inicio_responde_200_en_espanol()
    {
        var cliente = _fabrica.CreateClient();
        var respuesta = await cliente.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Contains("<html lang=\"es-CO\"", html);
    }
}
