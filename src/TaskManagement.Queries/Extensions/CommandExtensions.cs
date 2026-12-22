using Microsoft.Extensions.DependencyInjection;

namespace TaskManagement.Command.Extensions;

public static class CommandExtensions
{
    public static IServiceCollection AddCommandHandlers(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CommandExtensions).Assembly));
        return services;
    }
}