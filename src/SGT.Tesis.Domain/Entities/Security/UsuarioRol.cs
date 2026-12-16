using SGT.Tesis.Domain.Common;

namespace SGT.Tesis.Domain.Entities.Security;

/// <summary>Asignación usuario-rol (tabla dbo.UsuarioRoles).</summary>
public class UsuarioRol : BaseEntity<int>
{
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;

    public int? ProgramaId { get; set; }
    public DateTime FechaAsignacion { get; set; }
    public DateTime? FechaFin { get; set; }
}
