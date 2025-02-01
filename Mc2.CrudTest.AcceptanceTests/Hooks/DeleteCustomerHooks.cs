using Bank.Domain.Customers;
using BoDi;
using Moq;

namespace Mc2.CrudTest.AcceptanceTests.Hooks
{
    [Binding]
    [Scope(Tag = "DeleteCustomer")]
    public class DeleteCustomerHooks
    {
        private readonly IObjectContainer _objectContainer;

        public DeleteCustomerHooks(IObjectContainer objectContainer)
        {
            _objectContainer = objectContainer;
        }

        [BeforeScenario]
        public void RegisterMocks()
        {
            var mockRepository = new Mock<ICustomerRepository>();

            // Setup mock behavior for FindByIdAsync
            mockRepository.Setup(r => r.FindByIdAsyn(It.IsAny<int>()))
                          .ReturnsAsync((int id) =>
                          {
                              if (id == 1)
                              {
                                  var customer = Customer.create("Ali", "Daie", new DateTime(1995, 2, 2), "123456789", "example@example.com", "123456");
                                  customer.Id = 1;
                                  return customer;
                              }
                              return null;
                          });

            // Setup mock behavior for DeleteAsync
            mockRepository.Setup(r => r.DeleteAsync(It.IsAny<Customer>()));

            _objectContainer.RegisterInstanceAs(mockRepository.Object);
        }
    }
}
