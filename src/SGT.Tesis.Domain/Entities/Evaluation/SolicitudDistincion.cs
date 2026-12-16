using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Projects;

namespace SGT.Tesis.Domain.Entities.Evaluation;

/// <summary>Solicitud de distinción (tabla dbo.SolicitudesDistincion).</summary>
public class SolicitudDistincion : BaseEntity<int>
{
    public int ProyectoId { get; set; }
    public ProyectoTesis ProyectoTesis { get; set; } = null!;

    public string TipoDistincion { get; set; } = string.Empty;
    public string EstadoSolicitud { get; set; } = string.Empty;
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaResolucion { get; set; }
    public string? RutaDocumentoSoporte { get; set; }
}
