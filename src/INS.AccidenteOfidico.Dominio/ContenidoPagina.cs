namespace INS.AccidenteOfidico.Dominio;

/// <summary>Contenido estructurado de una página informativa (primeros auxilios, prevención, guía de reporte), guardado como JSON.</summary>
public class ContenidoPagina
{
    public required string Clave { get; set; }
    public required string Json { get; set; }
    public bool PendienteValidacion { get; set; }
}
