using Shared.Core.Domain.CQRS;

namespace Shared.Core.Domain.DomainEvents;

public class OrderPaymentFailed : IDomainEvent
{
    public Guid OrderId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
