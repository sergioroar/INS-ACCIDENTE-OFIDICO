namespace INS.AccidenteOfidico.Dominio;

public class Aviso
{
    public int Id { get; set; }
    public required string Titulo { get; set; }
    public NivelAviso Nivel { get; set; }
    public required string Texto { get; set; }
    public string? CodigoDepartamento { get; set; }
    public DateTimeOffset Publicado { get; set; }
    /// <summary>Fin de la vigencia; null si no vence.</summary>
    public DateTimeOffset? VigenteHasta { get; set; }
    /// <summary>Fuente oficial del aviso (boletín, circular, alerta).</summary>
    public string? Fuente { get; set; }
    public bool PendienteValidacion { get; set; }
}
