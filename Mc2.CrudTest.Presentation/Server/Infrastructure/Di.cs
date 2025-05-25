using Mc2.CrudTest.Presentation.Server.Application._BASE.Services;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Repositories;
using Mc2.CrudTest.Presentation.Server.Infrastructure._BASE.Encryption;
using Mc2.CrudTest.Presentation.Server.Infrastructure._BASE.Persistence;
using Mc2.CrudTest.Presentation.Server.Infrastructure.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Mc2.CrudTest.Presentation.Server.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

            services.AddDbContextPool<AppDbContext>((sp, options) =>
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>())
            .UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<ICustomerRepository, CustomerRepository>();

            services.AddSingleton<IEncryptionService, EncryptionService>();

            return services;
        }
    }
}