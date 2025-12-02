using System.Collections.Generic;
using System.Threading.Tasks;
using UserManager.Domain.Entities;

namespace UserManager.Domain.Interfaces;

/// <summary>
/// Interfaz genérica para repositorios.
/// </summary>
/// <typeparam name="T">Tipo de entidad.</typeparam>
public interface IGenericRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Obtiene una entidad por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la entidad.</param>
    /// <returns>La entidad encontrada o null.</returns>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Obtiene todas las entidades.
    /// </summary>
    /// <returns>Una lista de todas las entidades.</returns>
    Task<IReadOnlyList<T>> GetAllAsync();

    /// <summary>
    /// Agrega una nueva entidad.
    /// </summary>
    /// <param name="entity">La entidad a agregar.</param>
    /// <returns>El identificador de la entidad agregada.</returns>
    Task<int> AddAsync(T entity);

    /// <summary>
    /// Actualiza una entidad existente.
    /// </summary>
    /// <param name="entity">La entidad a actualizar.</param>
    /// <returns>Verdadero si la actualización fue exitosa.</returns>
    Task<bool> UpdateAsync(T entity);

    /// <summary>
    /// Elimina una entidad por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la entidad.</param>
    /// <returns>Verdadero si la eliminación fue exitosa.</returns>
    Task<bool> DeleteAsync(int id);
}
