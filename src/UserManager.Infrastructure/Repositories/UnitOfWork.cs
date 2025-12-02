using UserManager.Domain.Interfaces;

namespace UserManager.Infrastructure.Repositories;

/// <summary>
/// Implementación del Unit of Work.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    public IUserRepository Users { get; }
    public IParametricRepository Parametrics { get; }

    public UnitOfWork(IUserRepository userRepository, IParametricRepository parametricRepository)
    {
        Users = userRepository;
        Parametrics = parametricRepository;
    }

    public void Dispose()
    {
        // Dapper maneja la conexión en cada llamada, no es necesario disposear nada aquí por ahora
        // a menos que mantengamos una conexión abierta en el UoW.
        // En este diseño, los repositorios abren y cierran conexiones por operación.
        GC.SuppressFinalize(this);
    }
}
