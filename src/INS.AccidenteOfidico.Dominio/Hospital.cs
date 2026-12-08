namespace INS.AccidenteOfidico.Dominio;

public class Hospital
{
    public int Id { get; set; }
    public string? CodigoREPS { get; set; }
    public required string Nombre { get; set; }
    public required string CodigoMunicipio { get; set; }
    public Municipio? Municipio { get; set; }
    public required string Direccion { get; set; }
    public string? Telefono { get; set; }
    public required string Horario { get; set; }
    public int NivelAtencion { get; set; }
    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
    public bool PendienteValidacion { get; set; }
    public List<HospitalAntiveneno> Antivenenos { get; set; } = [];
}
