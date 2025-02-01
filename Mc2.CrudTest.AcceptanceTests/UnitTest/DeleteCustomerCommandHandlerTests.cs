using Bank.Application.Customers.Commands.Delete;
using Bank.Domain.Customers;
using Moq;
using Xunit;

namespace Bank.Tests.Application.Customers.Commands
{
    public class DeleteCustomerCommandHandlerTests
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly DeleteCustomerCommandHandler _handler;

        public DeleteCustomerCommandHandlerTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _handler = new DeleteCustomerCommandHandler(_customerRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenCustomerDoeseNotExists()
        {
            // Arrange
             var command = new DeletCustomerCommand(1);
         
            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Customer does not exist", result.Error);
        }
    }
}
