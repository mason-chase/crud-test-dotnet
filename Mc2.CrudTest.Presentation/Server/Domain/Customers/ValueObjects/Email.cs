using System.ComponentModel.DataAnnotations;
using Mc2.CrudTest.Presentation.Server.Domain._BASE;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Enums;

namespace Mc2.CrudTest.Presentation.Server.Domain.Customers.ValueObjects;

public class Email : ValueObject<string>
{
    private static readonly EmailProvider[] ALLOWED_EMAIL_PROVIDERS =
   [
        EmailProvider.GMAIL,
        EmailProvider.YAHOO,
        EmailProvider.OUT_LOOK
    ];

    public override string Value { get; protected set; }

    private Email(string value)
    {
        Value = value;
    }

    // trusted source factory method 
    public static Email FromDomain(string value)
    {
        return new Email(value);
    }

    public static Email FromRaw(string value)
    {
        var attr = new EmailAddressAttribute();
        if (!attr.IsValid(value))
            throw new DomainException("Invalid email address");

        if (!TryGetProviderFromEmail(value, out var provider) || !ALLOWED_EMAIL_PROVIDERS.Contains(provider))
            throw new DomainException("Only gmail, yahoo, or outlook emails are allowed");

        return new Email(value);
    }

    private static bool TryGetProviderFromEmail(string email, out EmailProvider provider)
    {
        provider = default;

        var domain = email.Split('@').LastOrDefault()?.ToLowerInvariant();

        return domain switch
        {
            "gmail.com" => SetProvider(EmailProvider.GMAIL, out provider),
            "yahoo.com" => SetProvider(EmailProvider.YAHOO, out provider),
            "outlook.com" => SetProvider(EmailProvider.OUT_LOOK, out provider),
            _ => false
        };
    }
    private static bool SetProvider(EmailProvider value, out EmailProvider provider)
    {
        provider = value;
        return true;
    }

    public override string ToString() => Value;
}