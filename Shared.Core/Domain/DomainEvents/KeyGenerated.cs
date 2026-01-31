using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class KeyGenerated : IDomainEvent
{
    public Guid KeyId { get; set; }
}
