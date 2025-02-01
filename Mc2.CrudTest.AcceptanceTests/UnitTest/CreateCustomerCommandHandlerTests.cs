using Bank.Application.Customers.Commands.Create;
using Bank.Domain.Customers;
using Moq;
using Xunit;

namespace Bank.Tests.Application.Customers.Commands
{
    public class CreateCustomerCommandHandlerTests
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly CreateCustomerCommandHandler _handler;

        public CreateCustomerCommandHandlerTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _handler = new CreateCustomerCommandHandler(_customerRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenCustomerAlreadyExists()
        {
            // Arrange
            var command = new CreateCustomerCommand("Ali", "Daie", new DateTime(1980, 1, 1), "12346789",
                                                      "example@example.com", "123456");

            _customerRepositoryMock.Setup(repo => repo.FindByFilterasync(null, command.FirstName, command.LastName, command.DateOfBirth))
                                   .Returns(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Customer already exists", result.Error);
        }
    }
}
