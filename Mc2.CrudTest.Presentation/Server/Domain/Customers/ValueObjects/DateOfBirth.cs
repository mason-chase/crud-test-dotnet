using Mc2.CrudTest.Presentation.Server.Domain._BASE;

namespace Mc2.CrudTest.Presentation.Server.Domain.Customers.ValueObjects;

public class DateOfBirth : ValueObject<DateOnly>
{
    public override DateOnly Value { get; protected set; }

    private DateOfBirth(DateOnly value)
    {
        Value = value;
    }

    // trusted source factory method 
    public static DateOfBirth FromDomain(DateOnly value)
    {
        return new DateOfBirth(value);
    }

    public static DateOfBirth FromRaw(DateOnly value)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (value > today)
            throw new DomainException("Date of birth cannot be in the future");

        var age = today.Year - value.Year;
        if (value > today.AddYears(-age)) age--;
        if (age < 18)
            throw new DomainException("Customer must be at least 18 years old");

        return new DateOfBirth(value);
    }

    public int Age
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var age = today.Year - Value.Year;
            if (Value > today.AddYears(-age)) age--;
            return age;
        }
    }

    public override string ToString() => Value.ToString("yyyy-MM-dd");
}