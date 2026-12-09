using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace INS.AccidenteOfidico.Datos.Configuraciones;

public class EspecieConfiguracion : IEntityTypeConfiguration<Especie>
{
    public void Configure(EntityTypeBuilder<Especie> b)
    {
        b.ToTable("Especie");
        b.HasIndex(x => x.Slug).IsUnique();
        b.Property(x => x.Slug).HasMaxLength(80);
        b.Property(x => x.NombreCientifico).HasMaxLength(120);
        b.Property(x => x.EtiquetaNivel).HasMaxLength(80);
        b.Property(x => x.DescripcionRiesgo).HasMaxLength(400);
        b.Property(x => x.TipoVeneno).HasMaxLength(40);
        b.Property(x => x.DescripcionVeneno).HasMaxLength(400);
        b.Property(x => x.TamanoPromedio).HasMaxLength(40);
        b.Property(x => x.Actividad).HasMaxLength(40);
        b.Property(x => x.DescripcionActividad).HasMaxLength(200);
        b.Property(x => x.AntivenenoRecomendado).HasMaxLength(120);
        b.Property(x => x.Imagen).HasMaxLength(260);
        b.Property(x => x.CreditoImagen).HasMaxLength(300);
        b.HasMany(x => x.Departamentos).WithOne().HasForeignKey(x => x.IdEspecie);
    }
}

public class EspecieDepartamentoConfiguracion : IEntityTypeConfiguration<EspecieDepartamento>
{
    public void Configure(EntityTypeBuilder<EspecieDepartamento> b)
    {
        b.ToTable("EspecieDepartamento");
        b.HasKey(x => new { x.IdEspecie, x.CodigoDepartamento });
        b.Property(x => x.CodigoDepartamento).HasMaxLength(2).IsFixedLength();
        b.HasOne(x => x.Departamento).WithMany().HasForeignKey(x => x.CodigoDepartamento);
    }
}

public class DefinicionNivelConfiguracion : IEntityTypeConfiguration<DefinicionNivel>
{
    public void Configure(EntityTypeBuilder<DefinicionNivel> b)
    {
        b.ToTable("DefinicionNivel");
        b.HasKey(x => new { x.Grupo, x.Nivel });
        b.Property(x => x.Descripcion).HasMaxLength(200);
    }
}
