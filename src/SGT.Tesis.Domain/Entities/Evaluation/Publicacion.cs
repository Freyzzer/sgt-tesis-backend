using SGT.Tesis.Domain.Common;
using SGT.Tesis.Domain.Entities.Projects;

namespace SGT.Tesis.Domain.Entities.Evaluation;

/// <summary>Publicación (tabla dbo.Publicaciones).</summary>
public class Publicacion : BaseEntity<int>
{
    public int ProyectoId { get; set; }
    public ProyectoTesis ProyectoTesis { get; set; } = null!;

    public string Titulo { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public DateOnly? FechaAceptacion { get; set; }
    public DateOnly? FechaPublicacion { get; set; }
    public string? EvidenciaRuta { get; set; }
    public string? Doi { get; set; }
}
