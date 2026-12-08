using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace INS.AccidenteOfidico.Datos.Configuraciones;

public class DepartamentoConfiguracion : IEntityTypeConfiguration<Departamento>
{
    public void Configure(EntityTypeBuilder<Departamento> b)
    {
        b.ToTable("Departamento");
        b.HasKey(x => x.Codigo);
        b.Property(x => x.Codigo).HasMaxLength(2).IsFixedLength();
        b.Property(x => x.Nombre).HasMaxLength(80);
        b.HasMany(x => x.Municipios).WithOne(x => x.Departamento).HasForeignKey(x => x.CodigoDepartamento);
    }
}

public class MunicipioConfiguracion : IEntityTypeConfiguration<Municipio>
{
    public void Configure(EntityTypeBuilder<Municipio> b)
    {
        b.ToTable("Municipio");
        b.HasKey(x => x.Codigo);
        b.Property(x => x.Codigo).HasMaxLength(5).IsFixedLength();
        b.Property(x => x.CodigoDepartamento).HasMaxLength(2).IsFixedLength();
        b.Property(x => x.Nombre).HasMaxLength(80);
    }
}
