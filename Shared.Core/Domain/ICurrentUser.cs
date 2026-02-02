namespace Shared.Core.Domain;

public interface ICurrentUser
{
    Guid UserId { get; }
    Guid BasketId { get; }
    bool IsAuthenticated { get; }
}
