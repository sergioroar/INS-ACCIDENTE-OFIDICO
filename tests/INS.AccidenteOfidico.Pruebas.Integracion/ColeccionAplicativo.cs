namespace INS.AccidenteOfidico.Pruebas.Integracion;

/// <summary>Comparte un solo contenedor de SQL Server entre todas las clases de prueba.</summary>
[CollectionDefinition(Nombre)]
public class ColeccionAplicativo : ICollectionFixture<FabricaAplicativo>
{
    public const string Nombre = "Aplicativo";
}
