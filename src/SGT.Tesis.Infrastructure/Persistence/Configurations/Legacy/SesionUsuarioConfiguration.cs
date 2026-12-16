using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class SesionUsuarioConfiguration : IEntityTypeConfiguration<SesionUsuario>
{
    public void Configure(EntityTypeBuilder<SesionUsuario> builder)
    {
        builder.ToTable("SesionesUsuario");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("SesionID");
        builder.Property(s => s.UsuarioId).HasColumnName("UsuarioID");
        builder.Property(s => s.FechaInicio).IsRequired().HasColumnName("FechaInicio");
        builder.Property(s => s.FechaExpiracion).IsRequired().HasColumnName("FechaExpiracion");
        builder.Property(s => s.IpAddress).IsRequired().HasMaxLength(45).HasColumnName("IPAddress");
        builder.Property(s => s.UserAgent).IsRequired().HasMaxLength(500).HasColumnName("UserAgent");
        builder.Property(s => s.FechaCierre).HasColumnName("FechaCierre");
        builder.HasIndex(s => s.UsuarioId);
    }
}
