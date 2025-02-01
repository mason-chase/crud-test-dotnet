using Bank.Domain.Customers;
using BoDi;
using Castle.Core.Resource;
using Moq;

namespace Mc2.CrudTest.AcceptanceTests.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly IObjectContainer _objectContainer;

        public Hooks(IObjectContainer objectContainer)
        {
            _objectContainer = objectContainer;
        }

        [BeforeScenario]
        public void RegisterMocks()
        {
            var mockRepository = new Mock<ICustomerRepository>();

            #region create customer

            mockRepository.Setup(r => r.FindByFilterasync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()))
                          .Returns(false);
            
            mockRepository.Setup(r => r.AddAsync(It.IsAny<Customer>()))
                          .Callback<Customer>(c => c.Id = 1);
            #endregion create customer

            #region GetById
            mockRepository.Setup(r => r.FindByIdAsyn(It.IsAny<int>()))
                          .ReturnsAsync((int id) =>
                          {
                              if (id == 1)
                              {
                                 var customer = Customer.create("Ali", "Daie", DateTime.Now.AddYears(-30),
                                        "123456789", "example@example.com", "123456");
                                  customer.Id = 1;
                                  return customer;
                              }
                              return null;
                          });
            #endregion GetById

            #region getall
            mockRepository.Setup(r => r.GetAllasync())
                       .Returns(new List<Customer>
                       {
                             Customer.create("Ali", "Daie", DateTime.Now.AddYears(-30), "123456789", "example@example.com", "123456"),
                             Customer.create("Sara", "Daie", DateTime.Now.AddYears(-31),"123456789", "examplae@example.com", "123456")
                       }.AsQueryable());

            #endregion getall

            _objectContainer.RegisterInstanceAs(mockRepository.Object);
        }
    }
}