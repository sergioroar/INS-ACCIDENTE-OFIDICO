using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Web.Models;

/// <summary>Textos en español de las enumeraciones del reporte.</summary>
public static class EtiquetasReporte
{
    public static string De(TipoAnimal v) => v switch
    {
        TipoAnimal.Serpiente => "Serpiente",
        TipoAnimal.Escorpion => "Escorpión",
        TipoAnimal.Arana => "Araña",
        _ => "Otro animal",
    };

    public static string De(Gravedad v) => v switch
    {
        Gravedad.Leve => "Leve: dolor o hinchazón solo donde fue la picadura",
        Gravedad.Moderado => "Moderada: la hinchazón avanza o hay sangrado leve",
        Gravedad.Grave => "Grave: sangrado, desmayo, dificultad para respirar o ver",
        _ => "Fatal: la persona falleció",
    };

    public static string De(EstadoReporte v) => v switch
    {
        EstadoReporte.Recibido => "Recibido",
        EstadoReporte.EnVerificacion => "En verificación",
        EstadoReporte.Verificado => "Verificado",
        _ => "Descartado",
    };

    public static string De(AreaOcurrencia v) => v switch
    {
        AreaOcurrencia.Cabecera => "Cabecera municipal",
        AreaOcurrencia.CentroPoblado => "Centro poblado o corregimiento",
        _ => "Rural disperso (vereda, finca)",
    };

    public static string De(Genero v) => v switch
    {
        Genero.Masculino => "Masculino",
        Genero.Femenino => "Femenino",
        _ => "Otro",
    };

    public static string De(ParteCuerpo v) => v switch
    {
        ParteCuerpo.Mano => "Mano",
        ParteCuerpo.Pie => "Pie",
        ParteCuerpo.Pierna => "Pierna",
        ParteCuerpo.Brazo => "Brazo",
        ParteCuerpo.Torso => "Torso",
        ParteCuerpo.Cabeza => "Cabeza o cuello",
        _ => "Otra",
    };

    public static string De(TamanoSerpiente v) => v switch
    {
        TamanoSerpiente.Menor30 => "Menos de 30 cm",
        TamanoSerpiente.De30a100 => "De 30 cm a 1 m",
        _ => "Más de 1 m",
    };

    public static string De(TamanoEscorpion v) => v switch
    {
        TamanoEscorpion.Menor5 => "Menos de 5 cm",
        TamanoEscorpion.De5a10 => "De 5 a 10 cm",
        _ => "Más de 10 cm",
    };

    public static string De(TamanoArana v) => v switch
    {
        TamanoArana.Menor2 => "Menos de 2 cm",
        TamanoArana.De2a5 => "De 2 a 5 cm",
        _ => "Más de 5 cm",
    };

    public static string De(TipoTela v) => v switch
    {
        TipoTela.Irregular => "Irregular, como algodón",
        TipoTela.Circular => "Circular, en espiral",
        TipoTela.Embudo => "En forma de embudo",
        TipoTela.SinTela => "No tenía tela",
        _ => "No sé",
    };

    public static string De(NivelRiesgo v) => v switch
    {
        NivelRiesgo.G1 => "Grupo 1",
        NivelRiesgo.G2 => "Grupo 2",
        NivelRiesgo.G3 => "Grupo 3",
        NivelRiesgo.G4 => "Grupo 4",
        NivelRiesgo.G5 => "Grupo 5",
        _ => v.ToString(),
    };
}
