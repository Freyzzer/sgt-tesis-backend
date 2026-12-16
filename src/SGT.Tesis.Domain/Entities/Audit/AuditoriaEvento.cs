using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Domain.Entities.Audit;

/// <summary>Evento de auditoría (tabla dbo.AuditoriaEventos).</summary>
public class AuditoriaEvento : BaseEntity<int>
{
    public string AgregadoNombre { get; set; } = string.Empty;
    public string AgregadoId { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public string TipoEvento { get; set; } = string.Empty;
    public string DatosEvento { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
    public Guid? SessionId { get; set; }
    public string? IpAddress { get; set; }
}
