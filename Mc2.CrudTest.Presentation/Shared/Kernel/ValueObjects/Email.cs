namespace Mc2.CrudTest.Presentation.Shared.Kernel.ValueObjects
{
    public class Email
    {
        public string Value { get; private set; }

        private Email() { }

        public Email(string value)
        {
            Value = value;
        }
    }
}
