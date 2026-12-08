namespace INS.AccidenteOfidico.Dominio;

public class PreguntaFrecuente
{
    public int Id { get; set; }
    public CategoriaPregunta Categoria { get; set; }
    public int Orden { get; set; }
    public required string Pregunta { get; set; }
    public required string Respuesta { get; set; }
    public bool PendienteValidacion { get; set; }
}
