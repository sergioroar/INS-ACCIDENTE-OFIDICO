namespace INS.AccidenteOfidico.Dominio;

/// <summary>Municipio con su código DIVIPOLA de cinco dígitos.</summary>
public class Municipio
{
    public required string Codigo { get; set; }
    public required string Nombre { get; set; }
    public required string CodigoDepartamento { get; set; }
    public Departamento? Departamento { get; set; }
}
