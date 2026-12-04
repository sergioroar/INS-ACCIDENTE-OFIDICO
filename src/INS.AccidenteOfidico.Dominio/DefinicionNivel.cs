namespace INS.AccidenteOfidico.Dominio;

/// <summary>Texto que define cada nivel de riesgo en un catálogo.</summary>
public class DefinicionNivel
{
    public GrupoAnimal Grupo { get; set; }
    public NivelRiesgo Nivel { get; set; }
    public required string Descripcion { get; set; }
}
