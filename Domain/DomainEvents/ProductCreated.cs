using Domain.Common.CQRS;

namespace Domain.DomainEvents;

public class ProductCreated : IDomainEvent
{
    public Guid ProductId { get; set; }
}
