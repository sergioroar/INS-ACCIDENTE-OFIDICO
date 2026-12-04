using INS.AccidenteOfidico.Aplicacion.Avisos;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class AvisoServiceTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 4, 10, 0, 0, TimeSpan.FromHours(-5));

    private sealed class RepositorioFalso(params (Aviso, string?)[] avisos) : IAvisoRepositorio
    {
        public Task<IReadOnlyList<(Aviso Aviso, string? Departamento)>> ListarAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<(Aviso, string?)>>(avisos);
    }

    private static Aviso A(string titulo, NivelAviso nivel, int publicadoHaceDias, int? venceEnDias, string? fuente = null) => new()
    {
        Titulo = titulo, Nivel = nivel, Texto = "Texto", Fuente = fuente,
        Publicado = Ahora.AddDays(-publicadoHaceDias),
        VigenteHasta = venceEnDias is { } d ? Ahora.AddDays(d) : null,
    };

    [Fact] // HU-01
    public async Task VigentesAsync_excluye_vencidos_y_futuros_y_ordena_por_nivel_y_fecha()
    {
        var servicio = new AvisoService(new RepositorioFalso(
            (A("Vencido", NivelAviso.Urgente, 10, -1), null),
            (A("Futuro", NivelAviso.Urgente, -2, null), null),
            (A("Info reciente", NivelAviso.Info, 1, null), null),
            (A("Urgente", NivelAviso.Urgente, 3, 5, "Boletín INS"), "Córdoba"),
            (A("Media", NivelAviso.Media, 2, null), null),
            (A("Vence justo ahora", NivelAviso.Media, 2, 0), null)));

        var r = await servicio.VigentesAsync(Ahora, default);

        Assert.Equal(["Urgente", "Media", "Info reciente"], r.Select(a => a.Titulo));
        Assert.Equal("Boletín INS", r[0].Fuente);
        Assert.Equal("Córdoba", r[0].Departamento);
    }
}
