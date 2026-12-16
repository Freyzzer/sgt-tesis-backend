using SGT.Tesis.Domain.Common;

namespace SGT.Tesis.Domain.Entities.Security;

/// <summary>Rol (tabla dbo.Roles).</summary>
public class Rol : BaseEntity<int>
{
    public string NombreRol { get; set; } = string.Empty;

    public ICollection<UsuarioRol> UsuarioRoles { get; set; } = new List<UsuarioRol>();
}
