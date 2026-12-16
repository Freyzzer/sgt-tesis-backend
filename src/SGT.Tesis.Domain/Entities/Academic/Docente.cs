using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Domain.Entities.Academic;

/// <summary>Docente (tabla dbo.Docentes). PK = FK a Usuarios.</summary>
public class Docente : BaseEntity<int>
{
    public string Vinculacion { get; set; } = string.Empty;
    public DateOnly FechaIngreso { get; set; }
    public DateOnly? FechaSalida { get; set; }

    public Usuario Usuario { get; set; } = null!;
}
