using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRol>
{
    public void Configure(EntityTypeBuilder<UsuarioRol> builder)
    {
        builder.ToTable("UsuarioRoles");
        builder.HasKey(ur => ur.Id);
        builder.Property(ur => ur.Id).HasColumnName("UsuarioRolID");
        builder.Property(ur => ur.UsuarioId).HasColumnName("UsuarioID");
        builder.Property(ur => ur.RolId).HasColumnName("RolID");
        builder.Property(ur => ur.ProgramaId).HasColumnName("ProgramaID");
        builder.Property(ur => ur.FechaAsignacion).IsRequired().HasColumnName("FechaAsignacion");
        builder.Property(ur => ur.FechaFin).HasColumnName("FechaFin");
        builder.HasIndex(ur => ur.UsuarioId);
        builder.HasIndex(ur => new { ur.UsuarioId, ur.RolId, ur.ProgramaId }).IsUnique().HasFilter("[FechaFin] IS NULL");
    }
}
