using System;

namespace Mc2.CrudTest.Presentation.Server.Application.Commands
{
    public class DeleteCustomerCommand
    {
        public Guid CustomerId { get; set; }

        public DeleteCustomerCommand(Guid customerId)
        {
            CustomerId = customerId;
        }
    }
}
