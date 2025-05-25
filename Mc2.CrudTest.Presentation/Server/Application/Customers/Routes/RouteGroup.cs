using Mc2.CrudTest.Presentation.Server.Application._BASE.Interceptors;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.AddCustomer;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.UpdateCustomer;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.RemoveCustomer;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.ListCustomers;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Routes;

public static class CustomerRoutes
{
    public static RouteGroupBuilder MapCustomerRoutes(this RouteGroupBuilder group)
    {
        group.MapPost("", AddCustomerHandler.Handle)
            .WithName("AddCustomer")
            .AddEndpointFilter<ValidationFilter<AddCustomerInput>>();

        group.MapPatch("/{id}", UpdateCustomerHandler.Handle)
            .WithName("UpdateCustomer")
            .AddEndpointFilter<ValidationFilter<UpdateCustomerInput>>();

        group.MapDelete("/{id}", RemoveCustomerHandler.Handle)
            .WithName("RemoveCustomer");

        group.MapGet("", ListCustomersHandler.Handle)
            .WithName("ListCustomers");

        return group;
    }
}