using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Evaluation;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class SustentacionConfiguration : IEntityTypeConfiguration<Sustentacion>
{
    public void Configure(EntityTypeBuilder<Sustentacion> builder)
    {
        builder.ToTable("Sustentaciones");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("SustentacionID");
        builder.Property(s => s.ProyectoId).HasColumnName("ProyectoID");
        builder.Property(s => s.EstadoSustentacion).IsRequired().HasMaxLength(50).HasColumnName("EstadoSustentacion");
        builder.Property(s => s.Fecha).HasColumnName("Fecha");
        builder.Property(s => s.HoraInicio).HasColumnName("HoraInicio");
        builder.Property(s => s.HoraFin).HasColumnName("HoraFin");
        builder.Property(s => s.Aula).HasMaxLength(100).HasColumnName("Aula");
        builder.Property(s => s.Modalidad).HasMaxLength(50).HasColumnName("Modalidad");
        builder.Property(s => s.FechaCreacion).IsRequired().HasColumnName("FechaCreacion");
        builder.HasMany(s => s.Jurados).WithOne(j => j.Sustentacion).HasForeignKey(j => j.SustentacionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.ResultadoEvaluacion).WithOne(r => r.Sustentacion).HasForeignKey<ResultadoEvaluacion>(r => r.SustentacionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(s => s.ProyectoId);
        builder.HasIndex(s => s.Fecha);
    }
}
