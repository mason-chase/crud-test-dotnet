
using Mc2.CrudTest.Presentation.Server.Domain._BASE;
using MediatR;

namespace Mc2.CrudTest.Presentation.Server.Application._BASE.Interceptors;

public class DispatcherBehavior<TRequest, TResponse>
    (IMediator mediator)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IAggregateRoot
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {

        var response = await next(cancellationToken);

        var properties = typeof(TResponse).GetProperties();

        // Check each property
        foreach (var property in properties)
        {
            var value = property.GetValue(response);

            if (value == null)
                continue;

            if (IsAggregateType(property.PropertyType) ||
                (value != null && IsAggregateType(value.GetType())))
            {
                await DispatchDomainEvents(value as Aggregate);
            }
        }

        return response;
    }

    private async Task DispatchDomainEvents(Aggregate? aggregate)
    {
        if (aggregate == null) return;

        var domainEvents = aggregate.DomainEvents.ToList();

        aggregate.ClearDomainEvents();

        foreach (var domainEvent in domainEvents)
            await mediator.Publish(domainEvent);
    }

    private bool IsAggregateType(Type type)
    {
        return type == typeof(Aggregate) ||
               type.IsSubclassOf(typeof(Aggregate)) ||
               type.GetInterfaces().Any(i => i == typeof(IAggregateRoot));
    }
}