namespace Mc2.CrudTest.Core.Domain.Entities
{
    public abstract class AggregateRoot
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        private List<DomainEvent> _events = new();
        public IReadOnlyList<DomainEvent> Events => _events.AsReadOnly();
        protected void AddEvent(DomainEvent ev) => _events.Add(ev);
        public void ClearEvents() => _events.Clear();
    }
}
