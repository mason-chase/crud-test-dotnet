namespace Mc2.CrudTest.Presentation.Server.Domain._BASE;

public abstract class ValueObject<T>
{
    public abstract T Value { get; protected set; }

    public override bool Equals(object? obj)
    {
        if (obj is ValueObject<T> other)
        {
            return Value!.Equals(other.Value);
        }
        return false;
    }

    public override int GetHashCode() => Value!.GetHashCode();

    public static bool operator ==(ValueObject<T> left, ValueObject<T> right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(ValueObject<T> left, ValueObject<T> right) => !(left == right);
}