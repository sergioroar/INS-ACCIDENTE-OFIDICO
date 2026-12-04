using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace INS.AccidenteOfidico.Datos;

/// <summary>Usada por dotnet ef para generar migraciones sin levantar el aplicativo.</summary>
public class FabricaDisenoDbContext : IDesignTimeDbContextFactory<AplicativoDbContext>
{
    public AplicativoDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AplicativoDbContext>()
            .UseSqlServer("Server=localhost;Database=AccidenteOfidico;Trusted_Connection=True;TrustServerCertificate=True")
            .Options);
}
