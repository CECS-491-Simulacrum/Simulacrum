using Microsoft.Extensions.DependencyInjection;

namespace Simulacrum.Core.Application;

public static class DependencyInjection
{
    // register implementation so the application can receive it
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ObjectService>();
        services.AddScoped<WorkspaceService>();
        
        return services;
    }
}