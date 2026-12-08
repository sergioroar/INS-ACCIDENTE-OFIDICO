using INS.AccidenteOfidico.Aplicacion.Reportes;
using INS.AccidenteOfidico.Datos.Identidad;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class ReporteRepositorioTests
{
    private readonly FabricaAplicativo _fabrica;

    public ReporteRepositorioTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-21, Foco de revisión 1
    public async Task Carrera_en_IdCliente_devuelve_el_existente()
    {
        int idReportante;
        await using (var db = _fabrica.CrearDbContext())
        {
            var usuario = new Usuario { UserName = Sesiones.CelularUnico(), Nombre = "Carrera" };
            db.Users.Add(usuario);
            await db.SaveChangesAsync();
            idReportante = usuario.Id;
        }

        var dto = new NuevoReporteDto
        {
            IdCliente = Guid.NewGuid(),
            TipoAnimal = TipoAnimal.Serpiente,
            FechaIncidente = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            CodigoDepartamento = "68",
            CodigoMunicipio = "68689",
            Gravedad = Gravedad.Leve,
            AutorizaDatos = true,
        };

        using var alcance1 = _fabrica.Services.CreateScope();
        using var alcance2 = _fabrica.Services.CreateScope();
        var resultados = await Task.WhenAll(
            alcance1.ServiceProvider.GetRequiredService<IReporteService>().RegistrarAsync(dto, idReportante, default),
            alcance2.ServiceProvider.GetRequiredService<IReporteService>().RegistrarAsync(dto, idReportante, default));

        Assert.All(resultados, r => Assert.True(r.Exito));
        Assert.Equal(resultados[0].NumeroReporte, resultados[1].NumeroReporte);
        await using var lectura = _fabrica.CrearDbContext();
        Assert.Equal(1, await lectura.Reportes.CountAsync(r => r.IdCliente == dto.IdCliente));
    }
}
