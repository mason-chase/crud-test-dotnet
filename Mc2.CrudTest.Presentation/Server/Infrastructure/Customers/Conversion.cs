using Mc2.CrudTest.Presentation.Server.Domain.Customers.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Mc2.CrudTest.Presentation.Server.Infrastructure.Customers;

public static class CustomerConversion
{
    public static readonly ValueConverter<PhoneNumber, string> PhoneNumberNumberConverter =
        new(
            v => v.Value,
            v => PhoneNumber.FromDomain(v)); // country code will be set in config

    public static readonly ValueConverter<DateOfBirth, DateOnly> DateOfBirthConverter =
        new(
            v => v.Value,
            v => DateOfBirth.FromDomain(v));

    public static readonly ValueConverter<Email, string> EmailConverter =
        new(
            v => v.Value,
            v => Email.FromDomain(v));

    public static readonly ValueConverter<BankAccountNumber, string> BankAccountNumberConverter =
        new(
            v => v.Value,
            v => BankAccountNumber.FromDomain(v));
}