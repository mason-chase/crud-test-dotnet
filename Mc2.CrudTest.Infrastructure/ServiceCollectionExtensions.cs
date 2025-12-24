using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mc2.CrudTest.Domain.Repositories;
using Mc2.CrudTest.Infrastructure.Data;
using Mc2.CrudTest.Infrastructure.Repositories;

namespace Mc2.CrudTest.Infrastructure;

/// <summary>
/// Extension methods for registering infrastructure services in the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds infrastructure services to the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="connectionString">The database connection string.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        string connectionString)
    {
        // Register DbContext
        services.AddDbContext<CrudTestDbContext>(options =>
            options.UseSqlServer(connectionString,
                sqlServerOptionsAction: sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(CrudTestDbContext).Assembly.GetName().Name);
                    sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelaySeconds: 5, errorNumbersToAdd: null);
                }));

        // Register repositories
        services.AddScoped<ICustomerRepository, CustomerRepository>();

        return services;
    }

    /// <summary>
    /// Adds infrastructure services with in-memory database for testing.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddInfrastructureServicesForTesting(
        this IServiceCollection services)
    {
        // Register in-memory DbContext
        services.AddDbContext<CrudTestDbContext>(options =>
            options.UseInMemoryDatabase("CrudTestDb"));

        // Register repositories
        services.AddScoped<ICustomerRepository, CustomerRepository>();

        return services;
    }
}
