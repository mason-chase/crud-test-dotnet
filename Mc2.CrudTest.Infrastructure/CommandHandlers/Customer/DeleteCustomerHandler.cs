using Mc2.CrudTest.Core.Application.Commands;
using Mc2.CrudTest.Core.Domain.Entities;
using Mc2.CrudTest.Core.Domain.Exceptions;
using Mc2.CrudTest.Core.Domain.IRepositories;
using MediatR;

namespace Mc2.CrudTest.Infrastructure
{
    public class DeleteCustomerHandler : IRequestHandler<DeleteCustomerCommand>
    {
        private readonly IRepository<Customer> _repo;
        private readonly IEventStore _eventStore;

        public DeleteCustomerHandler(IRepository<Customer> repo, IEventStore eventStore)
        {
            _repo = repo;
            _eventStore = eventStore;
        }

        public async Task Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _repo.GetByIdAsync(request.Id);

            customer.Delete();
            await _repo.DeleteAsync(customer);
            await _eventStore.SaveEventsAsync(customer.Events);
        }
    }
}
