namespace INS.AccidenteOfidico.Dominio;

/// <summary>Aceptación de la política de tratamiento de datos (Ley 1581 de 2012).</summary>
public class ConsentimientoDatos
{
    public int Id { get; set; }
    public int IdUsuario { get; set; }
    public string VersionPolitica { get; set; } = "";
    public DateTimeOffset FechaAceptacion { get; set; }
    public string Ip { get; set; } = "";
}
