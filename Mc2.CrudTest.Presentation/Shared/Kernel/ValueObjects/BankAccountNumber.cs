namespace Mc2.CrudTest.Presentation.Shared.Kernel.ValueObjects
{
    public class BankAccountNumber
    {
        public string Value { get; private set; }

        public BankAccountNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Bank account cannot be empty.");
            Value = value;
        }

        public override bool Equals(object? obj) => obj is BankAccountNumber other && Value == other.Value;
        public override int GetHashCode() => Value.GetHashCode();
    }
}
