namespace Mc2.CrudTest.Presentation.Server.Application._BASE.Extensions.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}