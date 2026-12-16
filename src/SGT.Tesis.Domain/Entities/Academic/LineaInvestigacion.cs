using SGT.Tesis.Domain.Common;

namespace SGT.Tesis.Domain.Entities.Academic;

/// <summary>Línea de investigación (tabla dbo.LineasInvestigacion).</summary>
public class LineaInvestigacion : BaseEntity<int>
{
    public int ProgramaId { get; set; }
    public Programa Programa { get; set; } = null!;

    public string NombreLinea { get; set; } = string.Empty;
    public string CodigoLinea { get; set; } = string.Empty;
    public bool Activa { get; set; } = true;
}
