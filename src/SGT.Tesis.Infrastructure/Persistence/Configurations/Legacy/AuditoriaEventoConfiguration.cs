using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Audit;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class AuditoriaEventoConfiguration : IEntityTypeConfiguration<AuditoriaEvento>
{
    public void Configure(EntityTypeBuilder<AuditoriaEvento> builder)
    {
        builder.ToTable("AuditoriaEventos");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("EventoID");
        builder.Property(a => a.AgregadoNombre).IsRequired().HasMaxLength(100).HasColumnName("AgregadoNombre");
        builder.Property(a => a.AgregadoId).IsRequired().HasMaxLength(100).HasColumnName("AgregadoID");
        builder.Property(a => a.UsuarioId).HasColumnName("UsuarioID");
        builder.Property(a => a.TipoEvento).IsRequired().HasMaxLength(100).HasColumnName("TipoEvento");
        builder.Property(a => a.DatosEvento).IsRequired().HasColumnName("DatosEvento");
        builder.Property(a => a.FechaEvento).IsRequired().HasColumnName("FechaEvento");
        builder.Property(a => a.SessionId).HasColumnName("SessionID");
        builder.Property(a => a.IpAddress).HasMaxLength(45).HasColumnName("IpAddress");
        builder.HasOne(a => a.Usuario).WithMany().HasForeignKey(a => a.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(a => new { a.AgregadoNombre, a.AgregadoId });
        builder.HasIndex(a => a.FechaEvento);
    }
}
