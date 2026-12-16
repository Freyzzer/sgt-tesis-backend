using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Projects;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Domain.Entities.Documents;

/// <summary>Documento (tabla dbo.Documentos).</summary>
public class Documento : BaseEntity<int>
{
    public int? ProyectoId { get; set; }
    public ProyectoTesis? ProyectoTesis { get; set; }

    public string TipoDocumento { get; set; } = string.Empty;
    public string EstadoDocumento { get; set; } = string.Empty;

    public int PropietarioId { get; set; }
    public Usuario Propietario { get; set; } = null!;

    public string NombreOriginal { get; set; } = string.Empty;
    public string TipoMime { get; set; } = string.Empty;
    public long TamanoBytes { get; set; }
    public string HashContenido { get; set; } = string.Empty;

    public string BucketName { get; set; } = string.Empty;
    public string ObjectPath { get; set; } = string.Empty;
    public string ObjectUrl { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaEliminacion { get; set; }

    public ICollection<VersionDocumento> Versiones { get; set; } = new List<VersionDocumento>();
}
