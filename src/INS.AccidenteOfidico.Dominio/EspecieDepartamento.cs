namespace INS.AccidenteOfidico.Dominio;

/// <summary>Departamento donde se distribuye una especie.</summary>
public class EspecieDepartamento
{
    public int IdEspecie { get; set; }
    public required string CodigoDepartamento { get; set; }
    public Departamento? Departamento { get; set; }
}
