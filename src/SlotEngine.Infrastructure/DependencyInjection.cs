using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SlotEngine.Infrastructure.Persistence;
namespace SlotEngine.Infrastructure;


public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SlotEngine");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string SlotEngine not found.");
        }
        services.AddDbContext<SlotEngineDbContext>(options =>
            options.UseNpgsql(connectionString));
        return services;
    }
}