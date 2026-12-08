namespace INS.AccidenteOfidico.Web.Models;

// Campos anulables a propósito: la validación y sus mensajes en español viven en CuentaService.
public class RegistroVista
{
    public string? Nombre { get; set; }
    public string? Celular { get; set; }
    public string? Contrasena { get; set; }
    public string? ConfirmacionContrasena { get; set; }
    public bool AceptaPolitica { get; set; }
}

public class IngresoVista
{
    public string? Celular { get; set; }
    public string? Contrasena { get; set; }
}
