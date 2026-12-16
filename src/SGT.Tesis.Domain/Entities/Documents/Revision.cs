using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Domain.Entities.Documents;

/// <summary>Revisión de documento (tabla dbo.Revisiones).</summary>
public class Revision : BaseEntity<int>
{
    public int VersionId { get; set; }
    public VersionDocumento VersionDocumento { get; set; } = null!;

    public int RevisorId { get; set; }
    public Usuario Revisor { get; set; } = null!;

    public string Decision { get; set; } = string.Empty;
    public string? Comentario { get; set; }
    public DateTime FechaRevision { get; set; }
}
