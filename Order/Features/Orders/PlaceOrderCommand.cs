using Order.Domain.Aggregates;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.Orders;

public class PlaceOrderCommand : ICommand<Guid>
{
    public Guid BasketId { get; set; }
    public Guid? CustomerId { get; set; }
    public string PaymentType { get; set; } = "Card";
}

public class PlaceOrderCommandHandler(
    IRepository<Domain.Aggregates.Basket> basketRepository,
    IRepository<OrderAggregate> orderRepository
) : ICommandHandler<PlaceOrderCommand, Guid>
{
    public async Task<Guid> Handle(PlaceOrderCommand command, CancellationToken cancellationToken)
    {
        var basket =
            await basketRepository.GetByIdAsync(command.BasketId)
            ?? throw new InvalidOperationException("Basket not found");

        var orderItems = basket
            .Items.Select(i =>
                OrderItem.Create(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity)
            )
            .ToList();

        var order = OrderAggregate.Create(
            command.CustomerId ?? basket.CustomerId,
            orderItems,
            command.PaymentType
        );

        orderRepository.Add(order);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}
