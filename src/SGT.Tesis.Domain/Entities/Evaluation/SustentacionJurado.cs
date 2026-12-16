using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Domain.Entities.Evaluation;

/// <summary>Jurado de sustentación (tabla dbo.SustentacionJurados). Clave compuesta en configuración.</summary>
public class SustentacionJurado
{
    public int SustentacionId { get; set; }
    public Sustentacion Sustentacion { get; set; } = null!;

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public string RolJurado { get; set; } = string.Empty;
    public bool? Asistio { get; set; }
    public string? InformeConcepto { get; set; }
    public string? RutaInformePdf { get; set; }
}
