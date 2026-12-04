using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Testcontainers.MsSql;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

/// <summary>
/// Levanta el aplicativo completo contra un SQL Server en contenedor.
/// Todas las pruebas de integración la usan con IClassFixture&lt;FabricaAplicativo&gt;.
/// </summary>
public class FabricaAplicativo : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sql = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    /// <summary>Ruta absoluta de src/INS.AccidenteOfidico.Datos/Semilla.</summary>
    public string RutaSemilla { get; } = UbicarRutaSemilla();

    public string CadenaConexion => _sql.GetConnectionString();

    public async Task InitializeAsync() => await _sql.StartAsync();

    public new async Task DisposeAsync()
    {
        await _sql.DisposeAsync();
        await base.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Pruebas");
        builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Aplicativo"] = CadenaConexion,
                ["Semilla:Ruta"] = RutaSemilla,
            }));
    }

    private static string UbicarRutaSemilla()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "INS.AccidenteOfidico.sln")))
            dir = dir.Parent;
        if (dir is null) throw new InvalidOperationException("No se encontró la raíz de la solución.");
        return Path.Combine(dir.FullName, "src", "INS.AccidenteOfidico.Datos", "Semilla");
    }
}
