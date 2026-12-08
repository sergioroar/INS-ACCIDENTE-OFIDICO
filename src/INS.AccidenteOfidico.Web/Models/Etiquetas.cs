using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Web.Models;

/// <summary>Textos visibles de las enumeraciones.</summary>
public static class Etiquetas
{
    public static string Nivel(NivelRiesgo nivel) => nivel switch
    {
        NivelRiesgo.MuyAlto => "Muy alto",
        _ => nivel.ToString(),
    };

    public static string Categoria(CategoriaPregunta categoria) => categoria switch
    {
        CategoriaPregunta.Prevencion => "Prevención",
        CategoriaPregunta.Identificacion => "Identificación",
        _ => categoria.ToString(),
    };

    public static string ClaseAviso(NivelAviso nivel) => nivel switch
    {
        NivelAviso.Urgente => "aviso--urgente",
        NivelAviso.Media => "aviso--media",
        _ => "aviso--info",
    };

    public static string ImagenGenerica(GrupoAnimal grupo) => grupo switch
    {
        GrupoAnimal.Escorpion => "/img/escorpion-generico.svg",
        GrupoAnimal.Arana => "/img/arana-generica.svg",
        _ => "/img/serpiente-generica.svg",
    };

    public static string ClaseNivel(NivelRiesgo nivel) => nivel switch
    {
        NivelRiesgo.G1 or NivelRiesgo.MuyAlto => "nivel--critico",
        NivelRiesgo.G2 or NivelRiesgo.G3 or NivelRiesgo.Alto => "nivel--alto",
        NivelRiesgo.Moderado => "nivel--medio",
        _ => "nivel--bajo",
    };
}
