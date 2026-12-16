using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Domain.Entities.Documents;

/// <summary>Consentimiento de usuario (tabla dbo.ConsentimientosUsuarios).</summary>
public class ConsentimientoUsuario : BaseEntity<int>
{
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public int DocumentoLegalId { get; set; }
    public DocumentoLegal DocumentoLegal { get; set; } = null!;

    public DateTime FechaAceptacion { get; set; }
    public string IpAdress { get; set; } = string.Empty; // Nombre según SQL (IPAdress)
    public string UserAgent { get; set; } = string.Empty;
    public string MetodoAceptacion { get; set; } = string.Empty;
}
