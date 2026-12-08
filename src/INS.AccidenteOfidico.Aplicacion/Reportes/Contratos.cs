using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Reportes;

/// <summary>Reporte tal como llega del formulario o de la sincronización. <c>IdHospital = -1</c> significa "Otro".</summary>
public record NuevoReporteDto
{
    public Guid IdCliente { get; init; }
    public TipoAnimal? TipoAnimal { get; init; }
    public DateOnly? FechaIncidente { get; init; }
    public TimeOnly? HoraIncidente { get; init; }
    public string? CodigoDepartamento { get; init; }
    public string? CodigoMunicipio { get; init; }
    public AreaOcurrencia? AreaOcurrencia { get; init; }
    public Gravedad? Gravedad { get; init; }
    public double? Latitud { get; init; }
    public double? Longitud { get; init; }
    public int? EdadPaciente { get; init; }
    public Genero? Genero { get; init; }
    public ParteCuerpo? ParteCuerpo { get; init; }
    public int? IdHospital { get; init; }
    public string? HospitalOtro { get; init; }
    public string? Descripcion { get; init; }
    public bool AutorizaDatos { get; init; }
    public SerpienteDto? Serpiente { get; init; }
    public EscorpionDto? Escorpion { get; init; }
    public AranaDto? Arana { get; init; }
    public OtroDto? Otro { get; init; }
}

public record SerpienteDto(string? ColorPatron, TamanoSerpiente? Tamano, string? EspecieDeclarada, NivelRiesgo? GrupoDeclarado);

public record EscorpionDto(string? ColorGeneral, string? ColorCola, string? ColorAguijon, TamanoEscorpion? Tamano, bool? TenazasGrandes);

public record AranaDto(string? Color, TamanoArana? Tamano, string? Marcas, TipoTela? TipoTela, string? EspecieDeclarada);

public record OtroDto(string? DescripcionAnimal, string? Color, string? Tamano);

/// <summary>Errores indexados por propiedad del DTO; la llave vacía es un error general.</summary>
public record ResultadoReporte(bool Exito, int? NumeroReporte, EstadoReporte? Estado, bool YaExistia, IReadOnlyDictionary<string, string> Errores);

public record ReporteResumenDto(int Numero, DateOnly FechaIncidente, TipoAnimal TipoAnimal, EstadoReporte Estado);

public record ReporteExistente(int Id, int IdReportante, EstadoReporte Estado);

public interface IReporteRepositorio
{
    Task<ReporteExistente?> BuscarPorIdClienteAsync(Guid idCliente, CancellationToken ct);
    Task<string?> DepartamentoDeMunicipioAsync(string codigoMunicipio, CancellationToken ct);
    Task<bool> HospitalExisteAsync(int id, CancellationToken ct);

    /// <summary>Guarda el reporte y devuelve su número, o null si otro ya ocupó el mismo IdCliente.</summary>
    Task<int?> AgregarAsync(Reporte reporte, CancellationToken ct);

    Task<IReadOnlyList<ReporteResumenDto>> DelReportanteAsync(int idReportante, CancellationToken ct);
}

public interface IReporteService
{
    Task<ResultadoReporte> RegistrarAsync(NuevoReporteDto dto, int idReportante, CancellationToken ct);
    Task<IReadOnlyList<ReporteResumenDto>> MisReportesAsync(int idReportante, CancellationToken ct);
}
