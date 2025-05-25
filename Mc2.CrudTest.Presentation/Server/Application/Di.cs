using System.Reflection;
using FluentValidation;
using Mc2.CrudTest.Presentation.Server.Application._BASE.Interceptors;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.AddCustomer;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.UpdateCustomer;

namespace Mc2.CrudTest.Presentation.Server.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<AppExceptionHandler>();

        services.AddScoped<IValidator<AddCustomerInput>, AddCustomerInputValidator>();
        services.AddScoped<IValidator<UpdateCustomerInput>, UpdateCustomerInputValidator>();

        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            config.AddOpenBehavior(typeof(LoggingBehavior<,>));
            config.AddOpenBehavior(typeof(DispatcherBehavior<,>));
        });
        return services;
    }

    public static WebApplication UseApplicationServices(this WebApplication app)
    {

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "v1");
            });
        }

        app.MapGroup("/api/v1/customers")
        .MapCustomerRoutes();

        app.UseExceptionHandler();

        app.UseHttpsRedirection();

        return app;
    }
}