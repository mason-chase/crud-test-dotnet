using Bank.Application.Customers.Commands.Create;
using Bank.Application.Customers.Commands.Update;
using Mc2.CrudTest.Presentation.Shared;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bank.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<IRequestHandler<CreateCustomerCommand, Result<int>>, CreateCustomerCommandHandler>();
        services.AddTransient<IRequestHandler<UpdateCustomerCommand, Result<int>>, UpdateCustomerCommandHandler>();

        return services;
    }
}
