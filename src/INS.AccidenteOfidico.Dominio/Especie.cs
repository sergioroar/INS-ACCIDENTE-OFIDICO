namespace INS.AccidenteOfidico.Dominio;

/// <summary>Especie de importancia médica: serpiente, escorpión o araña.</summary>
public class Especie
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public GrupoAnimal Grupo { get; set; }
    public List<string> NombresComunes { get; set; } = [];
    public required string NombreCientifico { get; set; }
    public NivelRiesgo Nivel { get; set; }
    public required string EtiquetaNivel { get; set; }
    public required string DescripcionRiesgo { get; set; }
    public string? TipoVeneno { get; set; }
    public string? DescripcionVeneno { get; set; }
    public string? TamanoPromedio { get; set; }
    public string? Actividad { get; set; }
    public string? DescripcionActividad { get; set; }
    public List<string> Sintomas { get; set; } = [];
    public string? Identificacion { get; set; }
    public string? Habitat { get; set; }
    public string? Comportamiento { get; set; }
    public string? Alimentacion { get; set; }
    public string? AntivenenoRecomendado { get; set; }
    public List<string> PasosSiLaEncuentra { get; set; } = [];
    public string? Imagen { get; set; }
    /// <summary>Autor, fuente y licencia de la imagen; se muestra junto a ella (CC BY-NC-ND 4.0 exige atribución).</summary>
    public string? CreditoImagen { get; set; }
    public bool PendienteValidacion { get; set; }
    public List<EspecieDepartamento> Departamentos { get; set; } = [];
}
