using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Academic;
using SGT.Tesis.Domain.Entities.Documents;
using SGT.Tesis.Domain.Entities.Evaluation;

namespace SGT.Tesis.Domain.Entities.Projects;

/// <summary>Proyecto de tesis (tabla dbo.ProyectosTesis).</summary>
public class ProyectoTesis : BaseEntity<int>
{
    public int EstudianteId { get; set; }
    public Estudiante Estudiante { get; set; } = null!;

    public int LineaId { get; set; }
    public LineaInvestigacion LineaInvestigacion { get; set; } = null!;

    public string Titulo { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFinEsperada { get; set; }
    public DateTime? FechaFinReal { get; set; }
    public string EstadoProyecto { get; set; } = string.Empty;

    public ICollection<ProyectoTutor> Tutores { get; set; } = new List<ProyectoTutor>();
    public ICollection<Documento> Documentos { get; set; } = new List<Documento>();
    public ICollection<Sustentacion> Sustentaciones { get; set; } = new List<Sustentacion>();
    public ICollection<SolicitudDistincion> SolicitudesDistincion { get; set; } = new List<SolicitudDistincion>();
    public ICollection<Publicacion> Publicaciones { get; set; } = new List<Publicacion>();
}
