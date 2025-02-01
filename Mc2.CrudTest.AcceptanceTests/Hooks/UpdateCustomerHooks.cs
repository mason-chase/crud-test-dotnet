using Bank.Domain.Customers;
using BoDi;
using Moq;

namespace Mc2.CrudTest.AcceptanceTests.Hooks
{
    [Binding]
    [Scope(Tag = "UpdateCustomer")] 
    public class UpdateCustomerHooks
    {
        private readonly IObjectContainer _objectContainer;

        public UpdateCustomerHooks(IObjectContainer objectContainer)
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
                                  var customer = Customer.create("Ali", "Daie", new DateTime(1980, 1, 1), "123456789", "ali@example.com", "123456");
                                  customer.Id = 1;
                                  return customer;
                              }
                              return null;
                          });

            // Setup mock behavior for FindByFilterasync
            mockRepository.Setup(r => r.FindByFilterasync(1,"Karim", "Daie", new DateTime(1980, 1, 1)))
                          .Returns(false);

            mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Customer>()));

            _objectContainer.RegisterInstanceAs(mockRepository.Object);
        }
    }
}
