using Simulacrum.Application.Interfaces;
using Simulacrum.Infrastructure.Auth;
using Simulacrum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Simulacrum.Infrastructure.Persistence;
using Microsoft.Extensions.Options;
using Simulacrum.Core.Application;

// Supabase connection libraries
using Supabase.Core.Http;
using Supabase.Extensions.DependencyInjection;

namespace Simulacrum.Infrastructure;

public static class DependencyInjection
{
    /** register relationship with ASP.NET Core's dependency injection system
     *
     * EF Core General Guide: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
     * Npgsql provider-specific ASP.NET Core DI instructions: https://www.npgsql.org/efcore/?tabs=aspnet
     */
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Verifying DB connection string exists in configuration
        var connectionString = configuration.GetConnectionString("SimulacrumDatabase") 
                               ?? throw new InvalidOperationException("Connection string 'SimulacrumDatabase' not found.");
        
        // Verifying Both Supabase Env entries exist
        var supabaseUrl = configuration["SUPABASE_URL"]
                          ?? throw new InvalidOperationException("SUPABASE_URL not found");
        var supabaseKey = configuration["SUPABASE_KEY"] 
                          ?? throw new InvalidOperationException("SUPABASE_KEY not found");
        
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
        // when class requests IApplicationDbContext, ASP.NET Core will give ApplicationDbContext instance
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
         
        // Supabase client connection setup
        services.AddSupabase(supabaseUrl, supabaseKey, options =>
        {
            options.AutoConnectRealtime = false; // Switching to false, we don't need to connect unless asked
            options.AutoRefreshToken = false; // Without this, the server will start a refresh timer to clear user's tokens after x time has passed
            options.PostgrestRetry = new RetryOptions { MaxRetries = 3 };
        });
        
        // When a class requests authentication, the controller can respond with a SupabaseAuthService
        services.AddScoped<IAuthService, SupabaseAuthService>();

        return services;
    }
}