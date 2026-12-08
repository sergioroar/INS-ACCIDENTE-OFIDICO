using INS.AccidenteOfidico.Datos.Identidad;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace INS.AccidenteOfidico.Datos.Configuraciones;

public class ReporteConfiguracion : IEntityTypeConfiguration<Reporte>
{
    public void Configure(EntityTypeBuilder<Reporte> b)
    {
        b.ToTable("Reporte");
        b.HasIndex(x => x.IdCliente).IsUnique();
        b.Property(x => x.CodigoDepartamento).HasMaxLength(2).IsFixedLength();
        b.Property(x => x.CodigoMunicipio).HasMaxLength(5).IsFixedLength();
        b.Property(x => x.HospitalOtro).HasMaxLength(200);
        b.Property(x => x.Descripcion).HasMaxLength(1000);

        b.HasOne<Departamento>().WithMany().HasForeignKey(x => x.CodigoDepartamento).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Municipio>().WithMany().HasForeignKey(x => x.CodigoMunicipio).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.IdHospital).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdReportante).OnDelete(DeleteBehavior.Restrict);

        b.OwnsOne(x => x.Serpiente, d =>
        {
            d.ToTable("ReporteSerpiente");
            d.WithOwner().HasForeignKey("IdReporte");
            d.Property(x => x.ColorPatron).HasMaxLength(100);
            d.Property(x => x.EspecieDeclarada).HasMaxLength(100);
        });
        b.OwnsOne(x => x.Escorpion, d =>
        {
            d.ToTable("ReporteEscorpion");
            d.WithOwner().HasForeignKey("IdReporte");
            d.Property(x => x.ColorGeneral).HasMaxLength(100);
            d.Property(x => x.ColorCola).HasMaxLength(100);
            d.Property(x => x.ColorAguijon).HasMaxLength(100);
        });
        b.OwnsOne(x => x.Arana, d =>
        {
            d.ToTable("ReporteArana");
            d.WithOwner().HasForeignKey("IdReporte");
            d.Property(x => x.Color).HasMaxLength(100);
            d.Property(x => x.Marcas).HasMaxLength(100);
            d.Property(x => x.EspecieDeclarada).HasMaxLength(100);
        });
        b.OwnsOne(x => x.Otro, d =>
        {
            d.ToTable("ReporteOtro");
            d.WithOwner().HasForeignKey("IdReporte");
            d.Property(x => x.DescripcionAnimal).HasMaxLength(200);
            d.Property(x => x.Color).HasMaxLength(100);
            d.Property(x => x.Tamano).HasMaxLength(100);
        });
    }
}

public class ConsentimientoConfiguracion : IEntityTypeConfiguration<ConsentimientoDatos>
{
    public void Configure(EntityTypeBuilder<ConsentimientoDatos> b)
    {
        b.ToTable("ConsentimientoDatos");
        b.Property(x => x.VersionPolitica).HasMaxLength(10);
        b.Property(x => x.Ip).HasMaxLength(45);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario).OnDelete(DeleteBehavior.Restrict);
    }
}
