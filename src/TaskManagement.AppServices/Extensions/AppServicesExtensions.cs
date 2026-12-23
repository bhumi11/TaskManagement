using Microsoft.Extensions.DependencyInjection;
using TaskManagement.AppServices.Contracts;
using TaskManagement.AppServices.Services;

namespace TaskManagement.AppServices.Extensions;

public static class AppServicesExtensions
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        return services;
    }
}