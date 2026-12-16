using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Academic;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class ProgramaConfiguration : IEntityTypeConfiguration<Programa>
{
    public void Configure(EntityTypeBuilder<Programa> builder)
    {
        builder.ToTable("Programas");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("ProgramaID");
        builder.Property(p => p.NombrePrograma).IsRequired().HasMaxLength(150).HasColumnName("NombrePrograma");
        builder.Property(p => p.DuracionMeses).IsRequired().HasColumnName("DuracionMeses");
        builder.Property(p => p.Activo).IsRequired().HasColumnName("Activo");
        builder.Property(p => p.FechaEliminacion).HasColumnName("FechaEliminacion");
        builder.HasMany(p => p.Cohortes).WithOne(c => c.Programa).HasForeignKey(c => c.ProgramaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.LineasInvestigacion).WithOne(l => l.Programa).HasForeignKey(l => l.ProgramaId).OnDelete(DeleteBehavior.Restrict);
    }
}
