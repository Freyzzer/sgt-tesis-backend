using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Projects;

namespace SGT.Tesis.Domain.Entities.Evaluation;

/// <summary>Sustentación (tabla dbo.Sustentaciones).</summary>
public class Sustentacion : BaseEntity<int>
{
    public int ProyectoId { get; set; }
    public ProyectoTesis ProyectoTesis { get; set; } = null!;

    public string EstadoSustentacion { get; set; } = string.Empty;
    public DateOnly? Fecha { get; set; }
    public TimeOnly? HoraInicio { get; set; }
    public TimeOnly? HoraFin { get; set; }
    public string? Aula { get; set; }
    public string? Modalidad { get; set; }
    public DateTime FechaCreacion { get; set; }

    public ICollection<SustentacionJurado> Jurados { get; set; } = new List<SustentacionJurado>();
    public ResultadoEvaluacion? ResultadoEvaluacion { get; set; }
}
