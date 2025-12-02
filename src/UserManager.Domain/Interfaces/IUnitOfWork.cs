using System;

namespace UserManager.Domain.Interfaces;

/// <summary>
/// Interfaz para el patrón Unit of Work.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Repositorio de usuarios.
    /// </summary>
    IUserRepository Users { get; }

    /// <summary>
    /// Repositorio de tablas paramétricas.
    /// </summary>
    IParametricRepository Parametrics { get; }
}
