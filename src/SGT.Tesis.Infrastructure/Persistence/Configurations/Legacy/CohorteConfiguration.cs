using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Academic;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class CohorteConfiguration : IEntityTypeConfiguration<Cohorte>
{
    public void Configure(EntityTypeBuilder<Cohorte> builder)
    {
        builder.ToTable("Cohortes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("CohorteID");
        builder.Property(c => c.ProgramaId).HasColumnName("ProgramaID");
        builder.Property(c => c.Anio).IsRequired().HasColumnName("Anio");
        builder.Property(c => c.Periodo).IsRequired().HasColumnName("Periodo");
        builder.Property(c => c.FechaInicio).IsRequired().HasColumnName("FechaInicio");
        builder.Property(c => c.FechaFinEsperada).IsRequired().HasColumnName("FechaFinEsperada");
        builder.HasIndex(c => new { c.ProgramaId, c.Anio, c.Periodo }).IsUnique();
        builder.HasMany(c => c.Estudiantes).WithOne(e => e.Cohorte).HasForeignKey(e => e.CohorteId).OnDelete(DeleteBehavior.Restrict);
    }
}
