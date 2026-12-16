using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Documents;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class RevisionConfiguration : IEntityTypeConfiguration<Revision>
{
    public void Configure(EntityTypeBuilder<Revision> builder)
    {
        builder.ToTable("Revisiones");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("RevisionID");
        builder.Property(r => r.VersionId).HasColumnName("VersionID");
        builder.Property(r => r.RevisorId).HasColumnName("RevisorID");
        builder.Property(r => r.Decision).IsRequired().HasMaxLength(20).HasColumnName("Decision");
        builder.Property(r => r.Comentario).HasColumnName("Comentario");
        builder.Property(r => r.FechaRevision).IsRequired().HasColumnName("FechaRevision");
        builder.HasOne(r => r.Revisor).WithMany().HasForeignKey(r => r.RevisorId).OnDelete(DeleteBehavior.Restrict);
    }
}
