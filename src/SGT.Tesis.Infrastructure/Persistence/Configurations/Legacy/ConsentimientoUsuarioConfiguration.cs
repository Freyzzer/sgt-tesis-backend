using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Documents;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class ConsentimientoUsuarioConfiguration : IEntityTypeConfiguration<ConsentimientoUsuario>
{
    public void Configure(EntityTypeBuilder<ConsentimientoUsuario> builder)
    {
        builder.ToTable("ConsentimientosUsuarios");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("ConsentimientoID");
        builder.Property(c => c.UsuarioId).HasColumnName("UsuarioID");
        builder.Property(c => c.DocumentoLegalId).HasColumnName("DocumentoLegalID");
        builder.Property(c => c.FechaAceptacion).IsRequired().HasColumnName("FechaAceptacion");
        builder.Property(c => c.IpAdress).IsRequired().HasMaxLength(45).HasColumnName("IPAdress");
        builder.Property(c => c.UserAgent).IsRequired().HasMaxLength(500).HasColumnName("UserAgent");
        builder.Property(c => c.MetodoAceptacion).IsRequired().HasMaxLength(50).HasColumnName("MetodoAceptacion");
        builder.HasOne(c => c.Usuario).WithMany().HasForeignKey(c => c.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(c => c.DocumentoLegal).WithMany().HasForeignKey(c => c.DocumentoLegalId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => new { c.UsuarioId, c.DocumentoLegalId }).IsUnique();
        builder.HasIndex(c => c.UsuarioId);
    }
}
