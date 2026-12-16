using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Academic;

namespace SGT.Tesis.Domain.Entities.Security;

/// <summary>Usuario (tabla dbo.Usuarios).</summary>
public class Usuario : BaseEntity<int>
{
    public string CorreoElectronico { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Identificacion { get; set; } = string.Empty;
    public bool EstaActivo { get; set; } = true;
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaEliminacion { get; set; }

    public ICollection<UsuarioRol> UsuarioRoles { get; set; } = new List<UsuarioRol>();
    public ICollection<SesionUsuario> Sesiones { get; set; } = new List<SesionUsuario>();
    public Estudiante? Estudiante { get; set; }
    public Docente? Docente { get; set; }
}
