using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using UserManager.Application.Interfaces;
using UserManager.Application.Services;

namespace UserManager.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(UserManager.Application.Mappings.MappingProfile));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
