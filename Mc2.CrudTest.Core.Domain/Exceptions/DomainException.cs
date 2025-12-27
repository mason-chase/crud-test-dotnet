namespace Mc2.CrudTest.Core.Domain.Exceptions
{
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message) { }
        protected DomainException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class ValidationException : DomainException
    {
        public ValidationException(string message) : base(message) { }
    }

    public class DuplicateCustomerException : DomainException
    {
        public DuplicateCustomerException(string message) : base(message) { }
    }

    public class CustomerNotFoundException : DomainException
    {
        public CustomerNotFoundException(Guid customerId) 
            : base($"Customer with ID {customerId} was not found.") { }
    }
}

