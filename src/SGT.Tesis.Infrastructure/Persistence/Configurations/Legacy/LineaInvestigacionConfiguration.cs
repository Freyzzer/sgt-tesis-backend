using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Academic;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class LineaInvestigacionConfiguration : IEntityTypeConfiguration<LineaInvestigacion>
{
    public void Configure(EntityTypeBuilder<LineaInvestigacion> builder)
    {
        builder.ToTable("LineasInvestigacion");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("LineaID");
        builder.Property(l => l.ProgramaId).HasColumnName("ProgramaID");
        builder.Property(l => l.NombreLinea).IsRequired().HasMaxLength(200).HasColumnName("NombreLinea");
        builder.Property(l => l.CodigoLinea).IsRequired().HasMaxLength(20).HasColumnName("CodigoLinea");
        builder.Property(l => l.Activa).IsRequired().HasColumnName("Activa");
        builder.HasIndex(l => l.CodigoLinea).IsUnique();
    }
}
