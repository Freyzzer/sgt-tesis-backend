using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Domain.Entities.Academic;

/// <summary>Estudiante (tabla dbo.Estudiantes). PK = FK a Usuarios.</summary>
public class Estudiante : BaseEntity<int>
{
    public int CohorteId { get; set; }
    public Cohorte Cohorte { get; set; } = null!;

    public DateTime FechaAdmision { get; set; }
    public DateTime? FechaEgreso { get; set; }
    public decimal? PromedioAcumulado { get; set; }
    public int CreditosAprobados { get; set; }

    public Usuario Usuario { get; set; } = null!;
}
