using System.Diagnostics.CodeAnalysis;

namespace Shared.Core.Abstractions;

public class Result
{
    private readonly Error? _error;

    private Result()
    {
        IsSuccess = true;
    }

    private Result(Error error)
    {
        _error = error;
        IsSuccess = false;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public static Result Success() => new();

    public static Result Failure(Error error) => new(error);

    public bool HasError([NotNullWhen(true)] out Error? error)
    {
        error = _error;
        return IsFailure;
    }
}

public class Result<T>
{
    private readonly T? _value;
    private readonly Error? _error;

    public Result(T value)
    {
        _value = value;
        IsSuccess = true;
    }

    public Result(Error error)
    {
        _error = error;
        IsSuccess = false;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public bool HasError([NotNullWhen(true)] out Error? error, [NotNullWhen(false)] out T? value)
    {
        error = _error;
        value = _value;

        return IsFailure;
    }
}
