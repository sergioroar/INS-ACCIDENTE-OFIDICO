namespace INS.AccidenteOfidico.Pruebas.Integracion;

/// <summary>Rutas públicas del plan 1. Cada tarea agrega las suyas.</summary>
public static class RutasPublicas
{
    public static readonly string[] Todas =
    [
        "/",
        "/Serpientes",
        "/Escorpiones",
        "/Aranas",
        "/PrimerosAuxilios",
        "/Prevencion",
        "/Hospitales",
        "/CentroAyuda",
        "/CentroAyuda?pestana=preguntas",
        "/CentroAyuda?pestana=guia",
        "/CentroEducativo",
        "/CentroEducativo?pestana=cuestionarios",
        "/CentroEducativo/Articulo/campo",
        "/Cuenta/Registro",
        "/Cuenta/Ingreso",
        "/PoliticaDatos",
        "/SinConexion",
    ];

    public static TheoryData<string> Datos()
    {
        var datos = new TheoryData<string>();
        foreach (var r in Todas) datos.Add(r);
        return datos;
    }
}
