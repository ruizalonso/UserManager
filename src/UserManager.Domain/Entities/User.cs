namespace UserManager.Domain.Entities;

/// <summary>
/// Representa un usuario del sistema.
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// Nombre completo del usuario.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Número de teléfono del usuario.
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Dirección física del usuario.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Identificador del país de residencia.
    /// </summary>
    public int CountryId { get; set; }

    /// <summary>
    /// Identificador del departamento de residencia.
    /// </summary>
    public int DepartmentId { get; set; }

    /// <summary>
    /// Identificador del municipio de residencia.
    /// </summary>
    public int MunicipalityId { get; set; }

    /// <summary>
    /// Nombre del país (Propiedad de lectura para Dapper).
    /// </summary>
    public string CountryName { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del departamento (Propiedad de lectura para Dapper).
    /// </summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del municipio (Propiedad de lectura para Dapper).
    /// </summary>
    public string MunicipalityName { get; set; } = string.Empty;
}
