using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace INS.AccidenteOfidico.Datos.Configuraciones;

public class HospitalConfiguracion : IEntityTypeConfiguration<Hospital>
{
    public void Configure(EntityTypeBuilder<Hospital> b)
    {
        b.ToTable("Hospital");
        b.Property(x => x.CodigoREPS).HasMaxLength(20);
        b.Property(x => x.Nombre).HasMaxLength(200);
        b.Property(x => x.CodigoMunicipio).HasMaxLength(5).IsFixedLength();
        b.Property(x => x.Direccion).HasMaxLength(200);
        b.Property(x => x.Telefono).HasMaxLength(30);
        b.Property(x => x.Horario).HasMaxLength(80);
        b.HasOne(x => x.Municipio).WithMany().HasForeignKey(x => x.CodigoMunicipio);
        b.HasMany(x => x.Antivenenos).WithOne().HasForeignKey(x => x.IdHospital);
    }
}

public class HospitalAntivenenoConfiguracion : IEntityTypeConfiguration<HospitalAntiveneno>
{
    public void Configure(EntityTypeBuilder<HospitalAntiveneno> b)
    {
        b.ToTable("HospitalAntiveneno");
        b.HasKey(x => new { x.IdHospital, x.Tipo });
    }
}
