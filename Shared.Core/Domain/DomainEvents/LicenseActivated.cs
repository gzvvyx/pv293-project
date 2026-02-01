using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class LicenseActivated : IDomainEvent
{
    public required Guid LicenseId { get; set; }
}
