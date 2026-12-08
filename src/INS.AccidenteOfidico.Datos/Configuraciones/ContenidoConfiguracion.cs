using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace INS.AccidenteOfidico.Datos.Configuraciones;

public class ArticuloConfiguracion : IEntityTypeConfiguration<Articulo>
{
    public void Configure(EntityTypeBuilder<Articulo> b)
    {
        b.ToTable("Articulo");
        b.HasIndex(x => x.Slug).IsUnique();
        b.Property(x => x.Slug).HasMaxLength(80);
        b.Property(x => x.Titulo).HasMaxLength(200);
        b.Property(x => x.Resumen).HasMaxLength(400);
        b.Property(x => x.Categoria).HasMaxLength(40);
        b.OwnsMany(x => x.Secciones, s => s.ToJson());
    }
}

public class TerminoGlosarioConfiguracion : IEntityTypeConfiguration<TerminoGlosario>
{
    public void Configure(EntityTypeBuilder<TerminoGlosario> b)
    {
        b.ToTable("TerminoGlosario");
        b.HasIndex(x => x.Termino).IsUnique();
        b.Property(x => x.Termino).HasMaxLength(80);
        b.Property(x => x.Categoria).HasMaxLength(40);
        b.Property(x => x.Definicion).HasMaxLength(600);
    }
}

public class PreguntaFrecuenteConfiguracion : IEntityTypeConfiguration<PreguntaFrecuente>
{
    public void Configure(EntityTypeBuilder<PreguntaFrecuente> b)
    {
        b.ToTable("PreguntaFrecuente");
        b.Property(x => x.Pregunta).HasMaxLength(300);
        b.Property(x => x.Respuesta).HasMaxLength(1000);
    }
}

public class CuestionarioConfiguracion : IEntityTypeConfiguration<Cuestionario>
{
    public void Configure(EntityTypeBuilder<Cuestionario> b)
    {
        b.ToTable("Cuestionario");
        b.Property(x => x.Titulo).HasMaxLength(120);
        b.Property(x => x.Descripcion).HasMaxLength(300);
        b.HasMany(x => x.Preguntas).WithOne().HasForeignKey(x => x.IdCuestionario);
    }
}

public class PreguntaCuestionarioConfiguracion : IEntityTypeConfiguration<PreguntaCuestionario>
{
    public void Configure(EntityTypeBuilder<PreguntaCuestionario> b)
    {
        b.ToTable("PreguntaCuestionario");
        b.Property(x => x.Enunciado).HasMaxLength(300);
        b.Property(x => x.Correcta).HasConversion<string>().HasMaxLength(1);
        b.Property(x => x.Explicacion).HasMaxLength(600);
    }
}

public class AvisoConfiguracion : IEntityTypeConfiguration<Aviso>
{
    public void Configure(EntityTypeBuilder<Aviso> b)
    {
        b.ToTable("Aviso");
        b.Property(x => x.Fuente).HasMaxLength(200);
        b.HasIndex(x => new { x.Publicado, x.VigenteHasta });
        b.Property(x => x.Titulo).HasMaxLength(120);
        b.Property(x => x.Texto).HasMaxLength(600);
        b.Property(x => x.CodigoDepartamento).HasMaxLength(2).IsFixedLength();
    }
}
