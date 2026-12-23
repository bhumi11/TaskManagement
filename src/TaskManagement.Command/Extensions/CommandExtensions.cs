using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Command.Behaviors;

namespace TaskManagement.Command.Extensions;

public static class CommandExtensions
{
    public static IServiceCollection AddCommandHandlers(this IServiceCollection services)
    {
        var assembly = typeof(CommandExtensions).Assembly;

        services.AddValidatorsFromAssembly(assembly);      // finds every validator
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        return services;
    }
}