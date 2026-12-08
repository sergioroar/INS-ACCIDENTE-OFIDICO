using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Reportes;

public class ReporteService(IReporteRepositorio repositorio, TimeProvider reloj) : IReporteService
{
    private const string ErrorGeneral = "No pudimos registrar el reporte.";
    private static readonly TimeZoneInfo Bogota = ZonaBogota();

    public async Task<ResultadoReporte> RegistrarAsync(NuevoReporteDto dto, int idReportante, CancellationToken ct)
    {
        if (await ExistenteAsync(dto.IdCliente, idReportante, ct) is { } previo)
            return previo;

        var departamentoDelMunicipio = string.IsNullOrWhiteSpace(dto.CodigoMunicipio)
            ? null
            : await repositorio.DepartamentoDeMunicipioAsync(dto.CodigoMunicipio, ct);
        var hospitalValido = dto.IdHospital is int id && id > 0 && await repositorio.HospitalExisteAsync(id, ct);

        var ahora = reloj.GetUtcNow();
        var hoyBogota = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(ahora, Bogota).DateTime);
        var errores = ValidadorReporte.Validar(dto, hoyBogota, (d, _) => departamentoDelMunicipio == d, _ => hospitalValido);
        if (errores.Count > 0)
            return new ResultadoReporte(false, null, null, false, errores);

        var numero = await repositorio.AgregarAsync(Mapear(dto, idReportante, ahora), ct);
        if (numero is null)
            // Otra petición con el mismo IdCliente ganó la carrera contra el índice único.
            return await ExistenteAsync(dto.IdCliente, idReportante, ct) ?? Fallo();

        return new ResultadoReporte(true, numero, EstadoReporte.Recibido, false, new Dictionary<string, string>());
    }

    public Task<IReadOnlyList<ReporteResumenDto>> MisReportesAsync(int idReportante, CancellationToken ct) =>
        repositorio.DelReportanteAsync(idReportante, ct);

    private async Task<ResultadoReporte?> ExistenteAsync(Guid idCliente, int idReportante, CancellationToken ct)
    {
        if (idCliente == Guid.Empty || await repositorio.BuscarPorIdClienteAsync(idCliente, ct) is not { } existente)
            return null;
        return existente.IdReportante == idReportante
            ? new ResultadoReporte(true, existente.Id, existente.Estado, true, new Dictionary<string, string>())
            : Fallo();
    }

    private static ResultadoReporte Fallo() =>
        new(false, null, null, false, new Dictionary<string, string> { [""] = ErrorGeneral });

    private static Reporte Mapear(NuevoReporteDto d, int idReportante, DateTimeOffset ahora) => new()
    {
        IdCliente = d.IdCliente,
        TipoAnimal = d.TipoAnimal!.Value,
        FechaIncidente = d.FechaIncidente!.Value,
        HoraIncidente = d.HoraIncidente,
        CodigoDepartamento = d.CodigoDepartamento!,
        CodigoMunicipio = d.CodigoMunicipio!,
        AreaOcurrencia = d.AreaOcurrencia,
        Gravedad = d.Gravedad!.Value,
        Latitud = d.Latitud,
        Longitud = d.Longitud,
        EdadPaciente = d.EdadPaciente,
        Genero = d.Genero,
        ParteCuerpo = d.ParteCuerpo,
        IdHospital = d.IdHospital == -1 ? null : d.IdHospital,
        HospitalOtro = d.IdHospital == -1 ? d.HospitalOtro?.Trim() : null,
        Descripcion = string.IsNullOrWhiteSpace(d.Descripcion) ? null : d.Descripcion.Trim(),
        Estado = EstadoReporte.Recibido,
        IdReportante = idReportante,
        FechaRecepcion = ahora,
        Serpiente = d.TipoAnimal == TipoAnimal.Serpiente && d.Serpiente is { } s
            ? new ReporteSerpiente { ColorPatron = s.ColorPatron, Tamano = s.Tamano, EspecieDeclarada = s.EspecieDeclarada, GrupoDeclarado = s.GrupoDeclarado }
            : null,
        Escorpion = d.TipoAnimal == TipoAnimal.Escorpion && d.Escorpion is { } e
            ? new ReporteEscorpion { ColorGeneral = e.ColorGeneral, ColorCola = e.ColorCola, ColorAguijon = e.ColorAguijon, Tamano = e.Tamano, TenazasGrandes = e.TenazasGrandes }
            : null,
        Arana = d.TipoAnimal == TipoAnimal.Arana && d.Arana is { } a
            ? new ReporteArana { Color = a.Color, Tamano = a.Tamano, Marcas = a.Marcas, TipoTela = a.TipoTela, EspecieDeclarada = a.EspecieDeclarada }
            : null,
        Otro = d.TipoAnimal == TipoAnimal.Otro && d.Otro is { } o
            ? new ReporteOtro { DescripcionAnimal = o.DescripcionAnimal, Color = o.Color, Tamano = o.Tamano }
            : null,
    };

    private static TimeZoneInfo ZonaBogota()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
        }
        catch (TimeZoneNotFoundException) when (TimeZoneInfo.TryConvertIanaIdToWindowsId("America/Bogota", out var windows))
        {
            return TimeZoneInfo.FindSystemTimeZoneById(windows);
        }
    }
}
