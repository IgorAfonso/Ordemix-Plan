namespace Ordemix.Application.Common;

public sealed class OperationResult<T>
{
    public bool Succeeded { get; private init; }
    public T? Value { get; private init; }
    public string Message { get; private init; } = "";
    public string? Detail { get; private init; }
    public int StatusCode { get; private init; }

    public static OperationResult<T> Success(T? value, string message) => new()
    {
        Succeeded = true,
        Value = value,
        Message = message,
        StatusCode = 200
    };

    public static OperationResult<T> Failure(string detail, int statusCode = 400) => new()
    {
        Succeeded = false,
        Detail = detail,
        StatusCode = statusCode
    };
}
