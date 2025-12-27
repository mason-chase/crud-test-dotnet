using Mc2.CrudTest.Core.Domain.Entities;
using NUnit.Framework;
using FluentAssertions;

namespace Mc2.CrudTest.UnitTests.Domain
{
    [TestFixture]
    public class CustomerTests
    {
        [Test]
        public void Create_WithValidData_ShouldCreateCustomerWithEvent()
        {
            
            var firstName = "John";
            var lastName = "Doe";
            var dob = new DateTime(1990, 1, 1);
            var phone = "+989123456789";
            var email = "john@example.com";
            var bankAcc = "1234567890";

            
            var customer = Customer.Create(firstName, lastName, dob, phone, email, bankAcc);

            
            customer.Should().NotBeNull();
            customer.Id.Should().NotBeEmpty();
            customer.FirstName.Should().Be(firstName);
            customer.LastName.Should().Be(lastName);
            customer.DateOfBirth.Should().Be(dob);
            customer.PhoneNumber.Should().Be(phone);
            customer.Email.Should().Be(email);
            customer.BankAccountNumber.Should().Be(bankAcc);
            customer.Events.Should().HaveCount(1);
            customer.Events.First().Should().BeOfType<CustomerCreatedEvent>();
        }

        [Test]
        public void Update_WithValidData_ShouldUpdateCustomerAndRaiseEvent()
        {
            
            var customer = Customer.Create("John", "Doe", new DateTime(1990, 1, 1), 
                "+989123456789", "john@example.com", "1234567890");
            customer.ClearEvents(); // Clear initial creation event

            var newFirstName = "Jane";
            var newLastName = "Smith";

            
            customer.Update(newFirstName, newLastName, new DateTime(1990, 1, 1), 
                "+989123456789", "jane@example.com", "1234567890");

            
            customer.FirstName.Should().Be(newFirstName);
            customer.LastName.Should().Be(newLastName);
            customer.Events.Should().HaveCount(1);
            customer.Events.First().Should().BeOfType<CustomerUpdatedEvent>();
        }

        [Test]
        public void Delete_ShouldRaiseDeleteEvent()
        {
            
            var customer = Customer.Create("John", "Doe", new DateTime(1990, 1, 1), 
                "+989123456789", "john@example.com", "1234567890");
            customer.ClearEvents();

            
            customer.Delete();

            
            customer.Events.Should().HaveCount(1);
            customer.Events.First().Should().BeOfType<CustomerDeletedEvent>();
        }
    }
}

