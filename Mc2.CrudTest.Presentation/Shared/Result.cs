using System.Text.Json.Serialization;

namespace Mc2.CrudTest.Presentation.Shared;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T Value { get; }
    public string Error { get; }

    public Result() { }

    [JsonConstructor]
    private Result(T value, bool isSuccess, string error)
    {
        Value = value;
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result<T> Success(T value) => new Result<T>(value, true, string.Empty);
    public static Result<T> Failure(string error) => new Result<T>(default, false, error);
}
