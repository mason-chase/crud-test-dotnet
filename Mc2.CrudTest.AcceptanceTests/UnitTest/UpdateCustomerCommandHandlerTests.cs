using Bank.Application.Customers.Commands.Update;
using Bank.Domain.Customers;
using Moq;
using Xunit;

namespace Bank.Tests.Application.Customers.Commands
{
    public class UpdateCustomerCommandHandlerTests
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly UpdateCustomerCommandHandler _handler;

        public UpdateCustomerCommandHandlerTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _handler = new UpdateCustomerCommandHandler(_customerRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenCustomerAlreadyExists()
        {
            // Arrange
            var customer = Customer.create("Ali", "Daie", DateTime.Now.AddYears(-30), "123456789", "example@example.com", "123456");
            customer.Id = 1;

            var command = new UpdateCustomerCommand(1, "Ali", "Daie", new DateTime(1980, 1, 1), "12346789", "example@example.com", "123456");

            _customerRepositoryMock.Setup(repo => repo.FindByIdAsyn(1)).ReturnsAsync(customer);
            _customerRepositoryMock.Setup(repo => repo.FindByFilterasync(1,command.FirstName, command.LastName, command.DateOfBirth))
                                   .Returns(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Customer already exists", result.Error);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenCustomerDoeseNotExists()
        {
            // Arrange
             var command = new UpdateCustomerCommand(1, "Ali", "Daie", new DateTime(1980, 1, 1), "12346789", "example@example.com", "123456");
         
            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Customer does not exists", result.Error);
        }
    }
}
