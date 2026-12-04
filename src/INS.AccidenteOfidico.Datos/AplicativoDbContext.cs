using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos;

public class AplicativoDbContext(DbContextOptions<AplicativoDbContext> options) : DbContext(options)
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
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
    }
}
