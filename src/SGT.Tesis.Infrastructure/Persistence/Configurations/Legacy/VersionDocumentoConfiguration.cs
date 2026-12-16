using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Documents;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class VersionDocumentoConfiguration : IEntityTypeConfiguration<VersionDocumento>
{
    public void Configure(EntityTypeBuilder<VersionDocumento> builder)
    {
        builder.ToTable("VersionesDocumento");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).HasColumnName("VersionID");
        builder.Property(v => v.DocumentoId).HasColumnName("DocumentoID");
        builder.Property(v => v.NumeroVersion).IsRequired().HasColumnName("NumeroVersion");
        builder.Property(v => v.NombreOriginal).IsRequired().HasMaxLength(255).HasColumnName("NombreOriginal");
        builder.Property(v => v.HashContenido).IsRequired().HasMaxLength(128).HasColumnName("HashContenido");
        builder.Property(v => v.TamanoBytes).IsRequired().HasColumnName("TamanoBytes");
        builder.Property(v => v.BucketName).IsRequired().HasMaxLength(100).HasColumnName("BucketName");
        builder.Property(v => v.ObjectPath).IsRequired().HasMaxLength(500).HasColumnName("ObjectPath");
        builder.Property(v => v.ObjectUrl).IsRequired().HasMaxLength(500).HasColumnName("ObjectURL");
        builder.Property(v => v.ComentarioVersion).HasMaxLength(500).HasColumnName("ComentarioVersion");
        builder.Property(v => v.FechaSubida).IsRequired().HasColumnName("FechaSubida");
        builder.Property(v => v.SubidoPor).HasColumnName("SubidoPor");
        builder.HasOne(v => v.SubidoPorUsuario).WithMany().HasForeignKey(v => v.SubidoPor).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(v => v.Revisiones).WithOne(r => r.VersionDocumento).HasForeignKey(r => r.VersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(v => new { v.DocumentoId, v.NumeroVersion }).IsUnique();
        builder.HasIndex(v => v.DocumentoId);
    }
}
