using FluentAssertions;
using Mc2.CrudTest.Core.Application.Commands;
using Mc2.CrudTest.Core.Domain.Entities;
using Mc2.CrudTest.Core.Domain.IRepositories;
using Mc2.CrudTest.Infrastructure.CommandHandlers;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;

namespace Mc2.CrudTest.UnitTests.CommandHandlers
{
    [TestFixture]
    public class CreateCustomerHandlerTests
    {
        private Mock<IRepository<Customer>> _mockRepository;
        private Mock<IEventStore> _mockEventStore;
        private AppDbContext _dbContext;
        private CreateCustomerHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _mockRepository = new Mock<IRepository<Customer>>();
            _mockEventStore = new Mock<IEventStore>();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _dbContext = new AppDbContext(options);

            _handler = new CreateCustomerHandler(_mockRepository.Object, _mockEventStore.Object, _dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext?.Dispose();
        }

        [Test]
        public async Task Handle_WithValidData_ShouldCreateCustomer()
        {
            var command = new CreateCustomerCommand(
                "John", "Doe", new DateTime(1990, 1, 1),
                "+989123456789", "john@example.com", "1234567890");

            _mockRepository.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Customer, bool>>>()))
                .ReturnsAsync(false);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Customer>()))
                .Returns(Task.CompletedTask);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<Customer>()), Times.Once);
            _mockEventStore.Verify(e => e.SaveEventsAsync(It.IsAny<IEnumerable<DomainEvent>>()), Times.Once);
        }

        [Test]
        public async Task Handle_WithDuplicateEmail_ShouldThrowException()
        {
            var command = new CreateCustomerCommand(
                "John", "Doe", new DateTime(1990, 1, 1),
                "+989123456789", "john@example.com", "1234567890");

            var callCount = 0;
            _mockRepository.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Customer, bool>>>()))
                .ReturnsAsync(() =>
                {
                    callCount++;
                    return callCount == 2;
                });

            var exception = await Assert.ThrowsAsync<Exception>(async () => 
                await _handler.Handle(command, CancellationToken.None));
            
            exception.Message.Should().Contain("Duplicate email");
        }

        [Test]
        public async Task Handle_WithInvalidPhoneNumber_ShouldThrowException()
        {
            var command = new CreateCustomerCommand(
                "John", "Doe", new DateTime(1990, 1, 1),
                "123", "john@example.com", "1234567890");

            _mockRepository.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Customer, bool>>>()))
                .ReturnsAsync(false);

            await Assert.ThrowsAsync<Exception>(async () => 
                await _handler.Handle(command, CancellationToken.None));
        }

        [Test]
        public async Task Handle_WithInvalidEmail_ShouldThrowException()
        {
            var command = new CreateCustomerCommand(
                "John", "Doe", new DateTime(1990, 1, 1),
                "+989123456789", "invalid-email", "1234567890");

            _mockRepository.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Customer, bool>>>()))
                .ReturnsAsync(false);

            await Assert.ThrowsAsync<Exception>(async () => 
                await _handler.Handle(command, CancellationToken.None));
        }
    }
}

