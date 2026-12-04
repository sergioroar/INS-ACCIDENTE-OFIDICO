namespace INS.AccidenteOfidico.Dominio;

public class TerminoGlosario
{
    public int Id { get; set; }
    public required string Termino { get; set; }
    public required string Categoria { get; set; }
    public required string Definicion { get; set; }
    public bool PendienteValidacion { get; set; }
}
