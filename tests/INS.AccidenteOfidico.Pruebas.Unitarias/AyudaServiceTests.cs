using INS.AccidenteOfidico.Aplicacion.Ayuda;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class AyudaServiceTests
{
    private readonly AyudaService _servicio = new(new RepositorioAyudaFalso());

    [Fact] // HU-12
    public async Task CalificarAsync_cuenta_correctas()
    {
        var r = await _servicio.CalificarAsync(1, new Dictionary<int, char> { [11] = 'B', [12] = 'C', [13] = 'A', [14] = 'C', [15] = 'D' }, default);
        Assert.NotNull(r);
        Assert.Equal(3, r.Correctas);
        Assert.Equal(5, r.Total);
        Assert.Equal([11, 12, 13, 14, 15], r.Detalle.Select(d => d.IdPregunta));
        Assert.Equal('C', r.Detalle[2].RespuestaCorrecta);
        Assert.False(r.Detalle[2].Correcta);
    }

    [Fact] // HU-12
    public async Task CalificarAsync_pregunta_sin_responder_cuenta_como_incorrecta()
    {
        var r = await _servicio.CalificarAsync(1, new Dictionary<int, char> { [11] = 'b' }, default);
        Assert.NotNull(r);
        Assert.Equal(1, r.Correctas);
        Assert.Null(r.Detalle[1].Respuesta);
        Assert.False(r.Detalle[1].Correcta);
    }

    [Fact] // HU-12
    public async Task CalificarAsync_cuestionario_inexistente_devuelve_null() =>
        Assert.Null(await _servicio.CalificarAsync(99, new Dictionary<int, char>(), default));

    [Theory] // HU-10, Foco de revisión 1
    [InlineData("hemotoxico", null, new[] { "Hemotóxico" })]
    [InlineData("VENENO", null, new[] { "Hemotóxico", "Neurotóxico" })]
    [InlineData(null, "Síntomas", new[] { "Edema" })]
    [InlineData("", "", new[] { "Edema", "Hemotóxico", "Neurotóxico" })]
    public async Task GlosarioAsync_busca_sin_tildes(string? busqueda, string? categoria, string[] esperados)
    {
        var r = await _servicio.GlosarioAsync(busqueda, categoria, default);
        Assert.Equal(esperados, r.Select(t => t.Termino));
    }

    [Fact] // HU-10
    public async Task PreguntasAsync_ordena_y_busca_en_pregunta_y_respuesta()
    {
        Assert.Equal(["¿Cómo evito una mordedura?", "¿Debo succionar el veneno?"], (await _servicio.PreguntasAsync(null, default)).Select(p => p.Pregunta));
        Assert.Single(await _servicio.PreguntasAsync("botas", default));
    }
}
