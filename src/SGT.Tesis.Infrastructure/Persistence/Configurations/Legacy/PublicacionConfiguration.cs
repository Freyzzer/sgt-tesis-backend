using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Evaluation;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class PublicacionConfiguration : IEntityTypeConfiguration<Publicacion>
{
    public void Configure(EntityTypeBuilder<Publicacion> builder)
    {
        builder.ToTable("Publicaciones");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("PublicacionID");
        builder.Property(p => p.ProyectoId).HasColumnName("ProyectoID");
        builder.Property(p => p.Titulo).IsRequired().HasMaxLength(500).HasColumnName("Titulo");
        builder.Property(p => p.Categoria).IsRequired().HasMaxLength(50).HasColumnName("Categoria");
        builder.Property(p => p.FechaAceptacion).HasColumnName("FechaAceptacion");
        builder.Property(p => p.FechaPublicacion).HasColumnName("FechaPublicacion");
        builder.Property(p => p.EvidenciaRuta).HasMaxLength(500).HasColumnName("EvidenciaRuta");
        builder.Property(p => p.Doi).HasMaxLength(100).HasColumnName("DOI");
        builder.HasIndex(p => p.ProyectoId);
    }
}
