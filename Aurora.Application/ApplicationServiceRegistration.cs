using Aurora.Application.Interfaces;
using Aurora.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Aurora.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITurnoService, TurnoService>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}