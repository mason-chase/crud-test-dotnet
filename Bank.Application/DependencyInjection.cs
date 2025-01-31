using Bank.Application.Customers.Commands.Create;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bank.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<IRequestHandler<CreateCustomerCommand, int>, CreateCustomerCommandHandler>();

        return services;
    }
}
