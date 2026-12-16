using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Evaluation;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class SolicitudDistincionConfiguration : IEntityTypeConfiguration<SolicitudDistincion>
{
    public void Configure(EntityTypeBuilder<SolicitudDistincion> builder)
    {
        builder.ToTable("SolicitudesDistincion");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("SolicitudID");
        builder.Property(s => s.ProyectoId).HasColumnName("ProyectoID");
        builder.Property(s => s.TipoDistincion).IsRequired().HasMaxLength(50).HasColumnName("TipoDistincion");
        builder.Property(s => s.EstadoSolicitud).IsRequired().HasMaxLength(50).HasColumnName("EstadoSolicitud");
        builder.Property(s => s.FechaSolicitud).IsRequired().HasColumnName("FechaSolicitud");
        builder.Property(s => s.FechaResolucion).HasColumnName("FechaResolucion");
        builder.Property(s => s.RutaDocumentoSoporte).HasMaxLength(500).HasColumnName("RutaDocumentoSoporte");
        builder.HasIndex(s => new { s.ProyectoId, s.TipoDistincion }).IsUnique();
    }
}
