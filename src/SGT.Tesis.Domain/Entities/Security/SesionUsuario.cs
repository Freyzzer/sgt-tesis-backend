using SGT.Tesis.Domain.Common;

namespace SGT.Tesis.Domain.Entities.Security;

/// <summary>Sesión de usuario (tabla dbo.SesionesUsuario).</summary>
public class SesionUsuario : BaseEntity<Guid>
{
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public DateTime FechaInicio { get; set; }
    public DateTime FechaExpiracion { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public DateTime? FechaCierre { get; set; }
}
