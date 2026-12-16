using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Projects;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class ProyectoTutorConfiguration : IEntityTypeConfiguration<ProyectoTutor>
{
    public void Configure(EntityTypeBuilder<ProyectoTutor> builder)
    {
        builder.ToTable("ProyectoTutores");
        builder.HasKey(t => new { t.ProyectoId, t.DocenteId, t.FechaAsignacion });
        builder.Property(t => t.ProyectoId).HasColumnName("ProyectoID");
        builder.Property(t => t.DocenteId).HasColumnName("DocenteID");
        builder.Property(t => t.EsPrincipal).IsRequired().HasColumnName("EsPrincipal");
        builder.Property(t => t.FechaAsignacion).IsRequired().HasColumnName("FechaAsignacion");
        builder.Property(t => t.FechaDesvinculacion).HasColumnName("FechaDesvinculacion");
        builder.HasOne(t => t.ProyectoTesis).WithMany(p => p.Tutores).HasForeignKey(t => t.ProyectoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.Docente).WithMany().HasForeignKey(t => t.DocenteId).OnDelete(DeleteBehavior.Restrict);
    }
}
