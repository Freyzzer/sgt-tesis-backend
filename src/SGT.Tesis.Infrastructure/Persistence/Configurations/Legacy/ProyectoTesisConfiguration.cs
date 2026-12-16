using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Projects;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class ProyectoTesisConfiguration : IEntityTypeConfiguration<ProyectoTesis>
{
    public void Configure(EntityTypeBuilder<ProyectoTesis> builder)
    {
        builder.ToTable("ProyectosTesis");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("ProyectoID");
        builder.Property(p => p.EstudianteId).HasColumnName("EstudianteID");
        builder.Property(p => p.LineaId).HasColumnName("LineaID");
        builder.Property(p => p.Titulo).IsRequired().HasMaxLength(500).HasColumnName("Titulo");
        builder.Property(p => p.FechaInicio).IsRequired().HasColumnName("FechaInicio");
        builder.Property(p => p.FechaFinEsperada).HasColumnName("FechaFinEsperada");
        builder.Property(p => p.FechaFinReal).HasColumnName("FechaFinReal");
        builder.Property(p => p.EstadoProyecto).IsRequired().HasMaxLength(50).HasColumnName("EstadoProyecto");

        builder.HasOne(p => p.Estudiante).WithMany().HasForeignKey(p => p.EstudianteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.LineaInvestigacion).WithMany().HasForeignKey(p => p.LineaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.Tutores).WithOne(t => t.ProyectoTesis).HasForeignKey(t => t.ProyectoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.Documentos).WithOne(d => d.ProyectoTesis).HasForeignKey(d => d.ProyectoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.Sustentaciones).WithOne(s => s.ProyectoTesis).HasForeignKey(s => s.ProyectoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.SolicitudesDistincion).WithOne(s => s.ProyectoTesis).HasForeignKey(s => s.ProyectoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.Publicaciones).WithOne(pu => pu.ProyectoTesis).HasForeignKey(pu => pu.ProyectoId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.EstudianteId);
        builder.HasIndex(p => p.EstadoProyecto);
    }
}
