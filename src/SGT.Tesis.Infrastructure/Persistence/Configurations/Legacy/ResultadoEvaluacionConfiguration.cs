using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Evaluation;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class ResultadoEvaluacionConfiguration : IEntityTypeConfiguration<ResultadoEvaluacion>
{
    public void Configure(EntityTypeBuilder<ResultadoEvaluacion> builder)
    {
        builder.ToTable("ResultadosEvaluacion");
        builder.HasKey(r => r.SustentacionId);
        builder.Property(r => r.SustentacionId).HasColumnName("SustentacionID");
        builder.Property(r => r.CalificacionFinal).IsRequired().HasColumnType("decimal(3,1)").HasColumnName("CalificacionFinal");
        builder.Property(r => r.ActaAprobada).IsRequired().HasColumnName("ActaAprobada");
        builder.Property(r => r.RutaActaPdf).HasMaxLength(500).HasColumnName("RutaActaPDF");
        builder.Property(r => r.FechaRegistro).IsRequired().HasColumnName("FechaRegistro");
    }
}
