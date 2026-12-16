using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Domain.Entities.Documents;

/// <summary>Versión de documento (tabla dbo.VersionesDocumento).</summary>
public class VersionDocumento : BaseEntity<int>
{
    public int DocumentoId { get; set; }
    public Documento Documento { get; set; } = null!;

    public int NumeroVersion { get; set; }
    public string NombreOriginal { get; set; } = string.Empty;
    public string HashContenido { get; set; } = string.Empty;
    public long TamanoBytes { get; set; }
    public string BucketName { get; set; } = string.Empty;
    public string ObjectPath { get; set; } = string.Empty;
    public string ObjectUrl { get; set; } = string.Empty;
    public string? ComentarioVersion { get; set; }
    public DateTime FechaSubida { get; set; }

    public int SubidoPor { get; set; }
    public Usuario SubidoPorUsuario { get; set; } = null!;

    public ICollection<Revision> Revisiones { get; set; } = new List<Revision>();
}
