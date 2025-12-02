using System.Collections.Generic;
using System.Threading.Tasks;
using UserManager.Domain.Entities;

namespace UserManager.Domain.Interfaces;

/// <summary>
/// Interfaz para repositorios de tablas paramétricas (País, Departamento, Municipio).
/// </summary>
public interface IParametricRepository
{
    /// <summary>
    /// Obtiene todos los países.
    /// </summary>
    Task<IReadOnlyList<Country>> GetCountriesAsync();

    /// <summary>
    /// Obtiene los departamentos de un país específico.
    /// </summary>
    Task<IReadOnlyList<Department>> GetDepartmentsByCountryIdAsync(int countryId);

    /// <summary>
    /// Obtiene los municipios de un departamento específico.
    /// </summary>
    Task<IReadOnlyList<Municipality>> GetMunicipalitiesByDepartmentIdAsync(int departmentId);
    
    /// <summary>
    /// Verifica si un país existe.
    /// </summary>
    Task<bool> CountryExistsAsync(int id);

    /// <summary>
    /// Verifica si un departamento existe y pertenece al país dado.
    /// </summary>
    Task<bool> DepartmentExistsAsync(int id, int countryId);

    /// <summary>
    /// Verifica si un municipio existe y pertenece al departamento dado.
    /// </summary>
    Task<bool> MunicipalityExistsAsync(int id, int departmentId);
}
