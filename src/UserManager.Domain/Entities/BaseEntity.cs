namespace UserManager.Domain.Entities;

/// <summary>
/// Entidad base para todas las entidades del dominio.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Identificador único de la entidad.
    /// </summary>
    public int Id { get; set; }
}
