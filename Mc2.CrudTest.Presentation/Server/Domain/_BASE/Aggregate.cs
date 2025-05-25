namespace Mc2.CrudTest.Presentation.Server.Domain._BASE;

public interface IAggregateRoot { }

public abstract class Aggregate : Entity, IAggregateRoot
{
    private readonly IList<Event> _domainEvents = [];
    public IReadOnlyCollection<Event> DomainEvents => _domainEvents.AsReadOnly();

    public void ClearDomainEvents()
    {
        _domainEvents?.Clear();
    }

    public void AddDomainEvent(Event eventItem)
    {
        _domainEvents.Add(eventItem);
    }

    public void RemoveDomainEvent(Event eventItem)
    {
        _domainEvents?.Remove(eventItem);
    }
}