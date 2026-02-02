namespace Shared.Core.Domain.Abstractions;

public enum ErrorType
{
    NotFound,
    Validation,
    Unauthorized,
    Unspecified,
}

public sealed record Error
{
    private Error(ErrorType type, string message)
    {
        Type = type;
        Message = message;
    }

    public ErrorType Type { get; }
    public string Message { get; }

    public static Error NotFound(string message)
    {
        return new Error(ErrorType.NotFound, message);
    }

    public static Error Validation(string message)
    {
        return new Error(ErrorType.Validation, message);
    }

    public static Error Unauthorized(string message)
    {
        return new Error(ErrorType.Unauthorized, message);
    }

    public static Error Unspecified(string message)
    {
        return new Error(ErrorType.Unspecified, message);
    }
}
