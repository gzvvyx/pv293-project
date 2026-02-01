namespace Shared.Core.Domain.Exceptions;

public class ExternalServiceFailedException : Exception
{
    public ExternalServiceFailedException(string message)
        : base(message)
    {
    }
}
