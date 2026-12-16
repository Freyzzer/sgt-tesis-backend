namespace SGT.Tesis.Domain.Entities.Evaluation;

/// <summary>Resultado de evaluación (tabla dbo.ResultadosEvaluacion). PK = FK a Sustentaciones.</summary>
public class ResultadoEvaluacion
{
    public int SustentacionId { get; set; }
    public Sustentacion Sustentacion { get; set; } = null!;

    public decimal CalificacionFinal { get; set; }
    public bool ActaAprobada { get; set; }
    public string? RutaActaPdf { get; set; }
    public DateTime FechaRegistro { get; set; }
}
