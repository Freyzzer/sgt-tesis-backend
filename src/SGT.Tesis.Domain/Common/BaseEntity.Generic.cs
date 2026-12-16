namespace SGT.Tesis.Domain.Common;

/// <summary>
/// Entidad base genérica para el esquema SistemaPosgrados (IDs definidos por la BD/SQL).
/// No impone campos de auditoría porque cada tabla del esquema define sus propias columnas.
/// </summary>
public abstract class BaseEntity<TId>
{
    public TId Id { get; set; } = default!;
}
