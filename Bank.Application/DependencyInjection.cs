using Bank.Application.Customers.Commands.Create;
using Bank.Application.Customers.Commands.Delete;
using Bank.Application.Customers.Commands.Update;
using Bank.Application.Customers.Queries.GetAll;
using Bank.Application.Customers.Queries.GetById;
using Mc2.CrudTest.Presentation.Shared;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bank.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IRequestHandler<CreateCustomerCommand, Result<int>>, CreateCustomerCommandHandler>();
        services.AddScoped<IRequestHandler<UpdateCustomerCommand, Result<int>>, UpdateCustomerCommandHandler>();
        services.AddScoped<IRequestHandler<DeletCustomerCommand, Result<int>>, DeleteCustomerCommandHandler>();
        services.AddScoped <IRequestHandler<GetByIdQuery, Result<CustomerGetDto>>, GetByIdQueryHandler>();
        services.AddScoped <IRequestHandler<GetAllQuery, Result<List<CustomerGetDto>>>, GetAllQueryHandler>();

        return services;
    }
}
