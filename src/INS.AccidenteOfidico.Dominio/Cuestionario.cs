namespace INS.AccidenteOfidico.Dominio;

public class Cuestionario
{
    public int Id { get; set; }
    public required string Titulo { get; set; }
    public required string Descripcion { get; set; }
    public bool PendienteValidacion { get; set; }
    public List<PreguntaCuestionario> Preguntas { get; set; } = [];
}

public class PreguntaCuestionario
{
    public int Id { get; set; }
    public int IdCuestionario { get; set; }
    public int Orden { get; set; }
    public required string Enunciado { get; set; }
    /// <summary>Opciones en orden A, B, C, D.</summary>
    public List<string> Opciones { get; set; } = [];
    /// <summary>Letra de la opción correcta: A, B, C o D.</summary>
    public char Correcta { get; set; }
    public required string Explicacion { get; set; }
}
