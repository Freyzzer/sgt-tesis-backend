using SGT.Tesis.Domain.Common;

namespace SGT.Tesis.Domain.Entities.Academic;

/// <summary>Cohorte (tabla dbo.Cohortes).</summary>
public class Cohorte : BaseEntity<int>
{
    public int ProgramaId { get; set; }
    public Programa Programa { get; set; } = null!;

    public int Anio { get; set; }
    public int Periodo { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFinEsperada { get; set; }

    public ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
}
