using INS.AccidenteOfidico.Dominio;
using INS.AccidenteOfidico.Datos.Identidad;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos;

public class AplicativoDbContext(DbContextOptions<AplicativoDbContext> options) : IdentityDbContext<Usuario, IdentityRole<int>, int>(options)
{
    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<Municipio> Municipios => Set<Municipio>();
    public DbSet<Especie> Especies => Set<Especie>();
    public DbSet<DefinicionNivel> DefinicionesNivel => Set<DefinicionNivel>();
    public DbSet<Hospital> Hospitales => Set<Hospital>();
    public DbSet<Articulo> Articulos => Set<Articulo>();
    public DbSet<TerminoGlosario> Glosario => Set<TerminoGlosario>();
    public DbSet<PreguntaFrecuente> PreguntasFrecuentes => Set<PreguntaFrecuente>();
    public DbSet<Cuestionario> Cuestionarios => Set<Cuestionario>();
    public DbSet<Aviso> Avisos => Set<Aviso>();
    public DbSet<ContenidoPagina> ContenidosPagina => Set<ContenidoPagina>();
    public DbSet<Reporte> Reportes => Set<Reporte>();
    public DbSet<ConsentimientoDatos> Consentimientos => Set<ConsentimientoDatos>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("dbo");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AplicativoDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Las enumeraciones se guardan como texto para que la base sea legible por la OTIC.
        configurationBuilder.Properties<GrupoAnimal>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<NivelRiesgo>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<TipoAntiveneno>().HaveConversion<string>().HaveMaxLength(30);
        configurationBuilder.Properties<CategoriaPregunta>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<NivelAviso>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<TipoAnimal>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<Gravedad>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<AreaOcurrencia>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<Genero>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<ParteCuerpo>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<EstadoReporte>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<TamanoSerpiente>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<TamanoEscorpion>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<TamanoArana>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<TipoTela>().HaveConversion<string>().HaveMaxLength(20);
    }
}
