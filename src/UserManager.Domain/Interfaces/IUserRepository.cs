using UserManager.Domain.Entities;

namespace UserManager.Domain.Interfaces;

/// <summary>
/// Interfaz para el repositorio de usuarios.
/// </summary>
public interface IUserRepository : IGenericRepository<User>
{
    // Aquí se pueden agregar métodos específicos para usuarios si es necesario.
}
