namespace Smogorguard.Core.Models;

public sealed record OperationResult(bool IsSuccess, string? Message = null, Exception? Exception = null)
{
    public bool IsFailure => !IsSuccess;

    public static OperationResult Success(string? message = null) => new(true, message);

    public static OperationResult Failure(string message, Exception? exception = null) => new(false, message, exception);
}

public sealed record OperationResult<T>(bool IsSuccess, T? Value = default, string? Message = null, Exception? Exception = null)
{
    public bool IsFailure => !IsSuccess;

    public static OperationResult<T> Success(T value, string? message = null) => new(true, value, message);

    public static OperationResult<T> Failure(string message, Exception? exception = null) => new(false, default, message, exception);
}
