using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class UsuarioLegacyConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("UsuarioID");
        builder.Property(u => u.CorreoElectronico).IsRequired().HasMaxLength(256).HasColumnName("CorreoElectronico");
        builder.Property(u => u.NombreCompleto).IsRequired().HasMaxLength(200).HasColumnName("NombreCompleto");
        builder.Property(u => u.Identificacion).IsRequired().HasMaxLength(50).HasColumnName("Identificacion");
        builder.Property(u => u.EstaActivo).IsRequired().HasColumnName("EstaActivo");
        builder.Property(u => u.FechaRegistro).IsRequired().HasColumnName("FechaRegistro");
        builder.Property(u => u.FechaEliminacion).HasColumnName("FechaEliminacion");

        builder.HasIndex(u => u.CorreoElectronico).IsUnique();
        builder.HasIndex(u => u.Identificacion).IsUnique();

        builder.HasMany(u => u.UsuarioRoles).WithOne(ur => ur.Usuario).HasForeignKey(ur => ur.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(u => u.Sesiones).WithOne(s => s.Usuario).HasForeignKey(s => s.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(u => u.Estudiante).WithOne(e => e.Usuario).HasForeignKey<Domain.Entities.Academic.Estudiante>(e => e.Id).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(u => u.Docente).WithOne(d => d.Usuario).HasForeignKey<Domain.Entities.Academic.Docente>(d => d.Id).OnDelete(DeleteBehavior.Restrict);
    }
}
