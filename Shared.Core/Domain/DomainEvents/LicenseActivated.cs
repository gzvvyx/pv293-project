using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class LicenseActivated : IDomainEvent
{
    public Guid LicenseId { get; set; }
}
