namespace INS.AccidenteOfidico.Dominio;

/// <summary>Reporte de un incidente con animal venenoso enviado por un usuario registrado.</summary>
public class Reporte
{
    public int Id { get; set; }

    /// <summary>Identificador generado en el teléfono; evita duplicados al sincronizar sin conexión.</summary>
    public Guid IdCliente { get; set; }

    public TipoAnimal TipoAnimal { get; set; }
    public DateOnly FechaIncidente { get; set; }
    public TimeOnly? HoraIncidente { get; set; }
    public string CodigoDepartamento { get; set; } = "";
    public string CodigoMunicipio { get; set; } = "";
    public AreaOcurrencia? AreaOcurrencia { get; set; }
    public Gravedad Gravedad { get; set; }
    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
    public int? EdadPaciente { get; set; }
    public Genero? Genero { get; set; }
    public ParteCuerpo? ParteCuerpo { get; set; }
    public int? IdHospital { get; set; }
    public string? HospitalOtro { get; set; }
    public string? Descripcion { get; set; }
    public EstadoReporte Estado { get; set; }
    public int IdReportante { get; set; }
    public DateTimeOffset FechaRecepcion { get; set; }

    public ReporteSerpiente? Serpiente { get; set; }
    public ReporteEscorpion? Escorpion { get; set; }
    public ReporteArana? Arana { get; set; }
    public ReporteOtro? Otro { get; set; }
}

public class ReporteSerpiente
{
    public string? ColorPatron { get; set; }
    public TamanoSerpiente? Tamano { get; set; }
    public string? EspecieDeclarada { get; set; }

    /// <summary>Grupo de riesgo que declara quien reporta; nulo si no lo sabe.</summary>
    public NivelRiesgo? GrupoDeclarado { get; set; }
}

public class ReporteEscorpion
{
    public string? ColorGeneral { get; set; }
    public string? ColorCola { get; set; }
    public string? ColorAguijon { get; set; }
    public TamanoEscorpion? Tamano { get; set; }
    public bool? TenazasGrandes { get; set; }
}

public class ReporteArana
{
    public string? Color { get; set; }
    public TamanoArana? Tamano { get; set; }
    public string? Marcas { get; set; }
    public TipoTela? TipoTela { get; set; }
    public string? EspecieDeclarada { get; set; }
}

public class ReporteOtro
{
    public string? DescripcionAnimal { get; set; }
    public string? Color { get; set; }
    public string? Tamano { get; set; }
}
