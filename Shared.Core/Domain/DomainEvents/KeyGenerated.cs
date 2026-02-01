using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class KeyGenerated : IDomainEvent
{
    public required Guid LicenseId { get; set; }
    public required Guid KeyId { get; set; }
}
