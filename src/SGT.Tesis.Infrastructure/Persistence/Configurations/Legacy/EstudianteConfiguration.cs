using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Academic;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class EstudianteConfiguration : IEntityTypeConfiguration<Estudiante>
{
    public void Configure(EntityTypeBuilder<Estudiante> builder)
    {
        builder.ToTable("Estudiantes");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("EstudianteID");
        builder.Property(e => e.CohorteId).HasColumnName("CohorteID");
        builder.Property(e => e.FechaAdmision).IsRequired().HasColumnName("FechaAdmision");
        builder.Property(e => e.FechaEgreso).HasColumnName("FechaEgreso");
        builder.Property(e => e.PromedioAcumulado).HasColumnType("decimal(3,1)").HasColumnName("PromedioAcumulado");
        builder.Property(e => e.CreditosAprobados).IsRequired().HasColumnName("CreditosAprobados");
    }
}
