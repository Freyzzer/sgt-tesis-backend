using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Domain.Entities.Documents;

/// <summary>Documento legal (tabla dbo.DocumentosLegales).</summary>
public class DocumentoLegal : BaseEntity<int>
{
    public string TipoDocumento { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string ContenidoReferencia { get; set; } = string.Empty;
    public bool EsActivo { get; set; }
    public DateOnly FechaVigencia { get; set; }
    public DateTime FechaCreacion { get; set; }

    public int CreadoPor { get; set; }
    public Usuario CreadoPorUsuario { get; set; } = null!;
}
