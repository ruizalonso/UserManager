using Microsoft.Extensions.DependencyInjection;
using UserManager.Domain.Interfaces;
using UserManager.Infrastructure.Data;
using UserManager.Infrastructure.Repositories;

namespace UserManager.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<DapperContext>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IParametricRepository, ParametricRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
