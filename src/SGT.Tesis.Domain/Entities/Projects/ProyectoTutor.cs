using SGT.Tesis.Domain.Entities.Academic;

namespace SGT.Tesis.Domain.Entities.Projects;

/// <summary>Tutor por proyecto (tabla dbo.ProyectoTutores). Clave compuesta en configuración.</summary>
public class ProyectoTutor
{
    public int ProyectoId { get; set; }
    public ProyectoTesis ProyectoTesis { get; set; } = null!;

    public int DocenteId { get; set; }
    public Docente Docente { get; set; } = null!;

    public bool EsPrincipal { get; set; }
    public DateOnly FechaAsignacion { get; set; }
    public DateOnly? FechaDesvinculacion { get; set; }
}
