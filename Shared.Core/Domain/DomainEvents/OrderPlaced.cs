using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class OrderPlaced : IDomainEvent
{
    public Guid OrderId { get; set; }
}
