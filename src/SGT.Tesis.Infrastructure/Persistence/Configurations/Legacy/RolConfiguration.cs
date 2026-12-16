using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("RolID");
        builder.Property(r => r.NombreRol).IsRequired().HasMaxLength(50).HasColumnName("NombreRol");
        builder.HasIndex(r => r.NombreRol).IsUnique();
        builder.HasMany(r => r.UsuarioRoles).WithOne(ur => ur.Rol).HasForeignKey(ur => ur.RolId).OnDelete(DeleteBehavior.Restrict);
    }
}
