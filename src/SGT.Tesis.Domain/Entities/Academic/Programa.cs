using SGT.Tesis.Domain.Common;

namespace SGT.Tesis.Domain.Entities.Academic;

/// <summary>Programa (tabla dbo.Programas).</summary>
public class Programa : BaseEntity<int>
{
    public string NombrePrograma { get; set; } = string.Empty;
    public int DuracionMeses { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime? FechaEliminacion { get; set; }

    public ICollection<Cohorte> Cohortes { get; set; } = new List<Cohorte>();
    public ICollection<LineaInvestigacion> LineasInvestigacion { get; set; } = new List<LineaInvestigacion>();
}
