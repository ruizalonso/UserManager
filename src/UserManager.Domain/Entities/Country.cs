namespace UserManager.Domain.Entities;

/// <summary>
/// Representa un país en el sistema.
/// </summary>
public class Country : BaseEntity
{
    /// <summary>
    /// Nombre del país.
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
