namespace UserManager.Domain.Entities;

/// <summary>
/// Representa un municipio o ciudad asociado a un departamento.
/// </summary>
public class Municipality : BaseEntity
{
    /// <summary>
    /// Nombre del municipio.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Identificador del departamento al que pertenece.
    /// </summary>
    public int DepartmentId { get; set; }
}
