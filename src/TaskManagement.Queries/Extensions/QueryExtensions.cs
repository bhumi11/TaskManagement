using Microsoft.Extensions.DependencyInjection;

namespace TaskManagement.Queries.Extensions;

public static class QueryExtensions
{
    public static IServiceCollection AddQueryHandlers(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(QueryExtensions).Assembly));
        return services;
    }
}