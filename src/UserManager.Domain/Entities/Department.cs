namespace UserManager.Domain.Entities;

/// <summary>
/// Representa un departamento o estado asociado a un país.
/// </summary>
public class Department : BaseEntity
{
    /// <summary>
    /// Nombre del departamento.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Identificador del país al que pertenece.
    /// </summary>
    public int CountryId { get; set; }
}
