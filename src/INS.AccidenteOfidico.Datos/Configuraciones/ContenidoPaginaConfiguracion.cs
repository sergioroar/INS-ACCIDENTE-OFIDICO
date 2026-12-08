using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace INS.AccidenteOfidico.Datos.Configuraciones;

public class ContenidoPaginaConfiguracion : IEntityTypeConfiguration<ContenidoPagina>
{
    public void Configure(EntityTypeBuilder<ContenidoPagina> b)
    {
        b.ToTable("ContenidoPagina");
        b.HasKey(x => x.Clave);
        b.Property(x => x.Clave).HasMaxLength(40);
        b.Property(x => x.Json).HasColumnType("nvarchar(max)");
    }
}
