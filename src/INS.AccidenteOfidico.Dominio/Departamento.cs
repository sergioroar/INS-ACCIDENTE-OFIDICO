namespace INS.AccidenteOfidico.Dominio;

/// <summary>Departamento con su código DIVIPOLA de dos dígitos.</summary>
public class Departamento
{
    public required string Codigo { get; set; }
    public required string Nombre { get; set; }
    public List<Municipio> Municipios { get; set; } = [];
}
