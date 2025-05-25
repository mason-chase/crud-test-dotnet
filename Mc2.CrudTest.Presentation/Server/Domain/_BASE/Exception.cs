namespace Mc2.CrudTest.Presentation.Server.Domain._BASE;

public class DomainException : Exception
{
    public int ErrorCode { get; }

    public DomainException()
        : base("Domain Exception!")
    {
    }

    public DomainException(string message)
        : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public DomainException(string message, int errorCode)
        : base(message)
    {
        ErrorCode = errorCode;
    }
}