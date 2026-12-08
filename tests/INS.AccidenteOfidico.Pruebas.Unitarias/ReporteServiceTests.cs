using INS.AccidenteOfidico.Aplicacion.Reportes;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class ReporteServiceTests
{
    private sealed class Reloj(DateTimeOffset ahora) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => ahora;
    }

    private sealed class RepositorioFalso : IReporteRepositorio
    {
        public List<Reporte> Reportes { get; } = [];

        /// <summary>Simula otra petición que gana la carrera justo antes de insertar.</summary>
        public Reporte? GanadorDeCarrera { get; set; }

        public Task<ReporteExistente?> BuscarPorIdClienteAsync(Guid idCliente, CancellationToken ct) =>
            Task.FromResult(Reportes.Where(r => r.IdCliente == idCliente)
                .Select(r => new ReporteExistente(r.Id, r.IdReportante, r.Estado)).Cast<ReporteExistente?>().FirstOrDefault());

        public Task<string?> DepartamentoDeMunicipioAsync(string codigoMunicipio, CancellationToken ct) =>
            Task.FromResult<string?>(codigoMunicipio[..2]);

        public Task<bool> HospitalExisteAsync(int id, CancellationToken ct) => Task.FromResult(id == 1);

        public Task<int?> AgregarAsync(Reporte reporte, CancellationToken ct)
        {
            if (GanadorDeCarrera is { } g)
            {
                Reportes.Add(g);
                return Task.FromResult<int?>(null);
            }
            reporte.Id = Reportes.Count + 100;
            Reportes.Add(reporte);
            return Task.FromResult<int?>(reporte.Id);
        }

        public Task<IReadOnlyList<ReporteResumenDto>> DelReportanteAsync(int idReportante, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<ReporteResumenDto>>(Reportes.Where(r => r.IdReportante == idReportante)
                .OrderByDescending(r => r.FechaRecepcion)
                .Select(r => new ReporteResumenDto(r.Id, r.FechaIncidente, r.TipoAnimal, r.Estado)).ToList());
    }

    private static readonly DateTimeOffset Ahora = new(2026, 12, 8, 15, 0, 0, TimeSpan.Zero);

    private static (ReporteService, RepositorioFalso) Crear(DateTimeOffset? ahora = null)
    {
        var repo = new RepositorioFalso();
        return (new ReporteService(repo, new Reloj(ahora ?? Ahora)), repo);
    }

    [Fact] // HU-18, HU-19
    public async Task Registro_valido_queda_Recibido_con_numero()
    {
        var (servicio, repo) = Crear();
        var r = await servicio.RegistrarAsync(ValidadorReporteTests.Valido() with { IdHospital = -1, HospitalOtro = "Puesto de salud" }, 5, default);

        Assert.True(r.Exito);
        Assert.False(r.YaExistia);
        Assert.Equal(100, r.NumeroReporte);
        Assert.Equal(EstadoReporte.Recibido, r.Estado);
        var guardado = Assert.Single(repo.Reportes);
        Assert.Equal(5, guardado.IdReportante);
        Assert.Equal(Ahora, guardado.FechaRecepcion);
        Assert.Null(guardado.IdHospital); // -1 ("Otro") no es una llave de Hospital
        Assert.Equal("Puesto de salud", guardado.HospitalOtro);
        Assert.Equal(TamanoSerpiente.De30a100, guardado.Serpiente?.Tamano);
    }

    [Fact] // HU-21, Foco de revisión 1
    public async Task Mismo_IdCliente_devuelve_el_mismo_numero_sin_duplicar()
    {
        var (servicio, repo) = Crear();
        var dto = ValidadorReporteTests.Valido();
        var primero = await servicio.RegistrarAsync(dto, 5, default);
        var segundo = await servicio.RegistrarAsync(dto, 5, default);

        Assert.True(segundo.Exito);
        Assert.True(segundo.YaExistia);
        Assert.Equal(primero.NumeroReporte, segundo.NumeroReporte);
        Assert.Single(repo.Reportes);
    }

    [Fact] // HU-21
    public async Task IdCliente_de_otro_reportante_falla_sin_revelar()
    {
        var (servicio, _) = Crear();
        var dto = ValidadorReporteTests.Valido();
        await servicio.RegistrarAsync(dto, 5, default);
        var r = await servicio.RegistrarAsync(dto, 6, default);

        Assert.False(r.Exito);
        Assert.Null(r.NumeroReporte);
        Assert.Equal("No pudimos registrar el reporte.", r.Errores[""]);
    }

    [Fact] // HU-21, Foco de revisión 1
    public async Task Carrera_perdida_devuelve_el_reporte_ganador()
    {
        var (servicio, repo) = Crear();
        var dto = ValidadorReporteTests.Valido();
        repo.GanadorDeCarrera = new Reporte { Id = 42, IdCliente = dto.IdCliente, IdReportante = 5, Estado = EstadoReporte.Recibido };

        var r = await servicio.RegistrarAsync(dto, 5, default);

        Assert.True(r.YaExistia);
        Assert.Equal(42, r.NumeroReporte);
    }

    [Fact] // HU-19, Foco de revisión 3
    public async Task Fecha_de_hoy_en_Bogota_se_acepta_aunque_en_UTC_sea_manana()
    {
        // 2026-12-08T04:30Z son las 11:30 p. m. del 7 de diciembre en Bogotá.
        var (servicio, _) = Crear(new DateTimeOffset(2026, 12, 8, 4, 30, 0, TimeSpan.Zero));
        var hoy = await servicio.RegistrarAsync(ValidadorReporteTests.Valido() with { FechaIncidente = new DateOnly(2026, 12, 7) }, 5, default);
        var manana = await servicio.RegistrarAsync(ValidadorReporteTests.Valido() with { FechaIncidente = new DateOnly(2026, 12, 8) }, 5, default);

        Assert.True(hoy.Exito);
        Assert.Equal("La fecha no puede ser posterior a hoy.", manana.Errores["FechaIncidente"]);
    }

    [Fact] // HU-22
    public async Task MisReportes_lista_del_mas_reciente_al_mas_antiguo()
    {
        var (servicio, repo) = Crear();
        repo.Reportes.Add(new Reporte { Id = 1, IdReportante = 5, FechaRecepcion = Ahora.AddDays(-2), TipoAnimal = TipoAnimal.Arana });
        repo.Reportes.Add(new Reporte { Id = 2, IdReportante = 5, FechaRecepcion = Ahora, TipoAnimal = TipoAnimal.Serpiente });
        repo.Reportes.Add(new Reporte { Id = 3, IdReportante = 9, FechaRecepcion = Ahora });

        var r = await servicio.MisReportesAsync(5, default);

        Assert.Equal([2, 1], r.Select(x => x.Numero));
    }
}
