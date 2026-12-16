using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Evaluation;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class SustentacionJuradoConfiguration : IEntityTypeConfiguration<SustentacionJurado>
{
    public void Configure(EntityTypeBuilder<SustentacionJurado> builder)
    {
        builder.ToTable("SustentacionJurados");
        builder.HasKey(j => new { j.SustentacionId, j.UsuarioId });
        builder.Property(j => j.SustentacionId).HasColumnName("SustentacionID");
        builder.Property(j => j.UsuarioId).HasColumnName("UsuarioID");
        builder.Property(j => j.RolJurado).IsRequired().HasMaxLength(50).HasColumnName("RolJurado");
        builder.Property(j => j.Asistio).HasColumnName("Asistio");
        builder.Property(j => j.InformeConcepto).HasColumnName("InformeConcepto");
        builder.Property(j => j.RutaInformePdf).HasMaxLength(500).HasColumnName("RutaInformePDF");
        builder.HasOne(j => j.Usuario).WithMany().HasForeignKey(j => j.UsuarioId).OnDelete(DeleteBehavior.Restrict);
    }
}
