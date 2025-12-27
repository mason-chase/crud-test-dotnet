using Mc2.CrudTest.Core.Domain.Entities;

namespace Mc2.CrudTest.Core.Domain.IRepositories
{
    public interface IEventStore
    {
        Task SaveEventsAsync(IEnumerable<DomainEvent> events);
        Task<IEnumerable<DomainEvent>> GetEventsAsync(Guid aggregateId);
    }
}
