using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGT.Tesis.Domain.Entities.Academic;

namespace SGT.Tesis.Infrastructure.Persistence.Configurations.Legacy;

public class DocenteConfiguration : IEntityTypeConfiguration<Docente>
{
    public void Configure(EntityTypeBuilder<Docente> builder)
    {
        builder.ToTable("Docentes");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("DocenteID");
        builder.Property(d => d.Vinculacion).IsRequired().HasMaxLength(50).HasColumnName("Vinculacion");
        builder.Property(d => d.FechaIngreso).IsRequired().HasColumnName("FechaIngreso");
        builder.Property(d => d.FechaSalida).HasColumnName("FechaSalida");
    }
}
