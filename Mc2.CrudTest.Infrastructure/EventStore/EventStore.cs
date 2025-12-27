using Mc2.CrudTest.Core.Domain.Entities;
using Mc2.CrudTest.Core.Domain.IRepositories;
using Mc2.CrudTest.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Mc2.CrudTest.Infrastructure
{
    public class EventStore : IEventStore
    {
        private readonly Mc2.CrudTest.AppDbContext _context;

        public EventStore(Mc2.CrudTest.AppDbContext context) => _context = context;

        public async Task SaveEventsAsync(IEnumerable<DomainEvent> events)
        {
            foreach (var ev in events)
            {
                var eventData = new EventData
                {
                    AggregateId = ev.AggregateId,
                    Type = ev.GetType().Name,
                    Data = JsonConvert.SerializeObject(ev)
                };
                await _context.Events.AddAsync(eventData);
            }
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<DomainEvent>> GetEventsAsync(Guid aggregateId)
        {
            var eventDatas = await _context.Events.Where(e => e.AggregateId == aggregateId).OrderBy(e => e.Timestamp).ToListAsync();
            return eventDatas.Select(ed =>
            {
                var type = typeof(DomainEvent).Assembly.GetType($"Mc2.CrudTest.Core.Domain.Entities.{ed.Type}");
                if (type == null)
                    throw new InvalidOperationException($"Event type {ed.Type} not found");
                return (DomainEvent)JsonConvert.DeserializeObject(ed.Data, type)!;
            });
        }
    }
}
