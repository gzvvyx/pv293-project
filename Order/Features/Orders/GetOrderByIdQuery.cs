using Order.Domain.Aggregates;
using Order.Dtos;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.Orders;

public class GetOrderByIdQuery : IQuery<OrderDto>
{
    public Guid OrderId { get; set; }
}

public class GetOrderByIdQueryHandler(IRepository<OrderAggregate> orderRepository)
    : IQueryHandler<GetOrderByIdQuery, OrderDto>
{
    public async Task<OrderDto> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken)
    {
        var order =
            await orderRepository.GetByIdAsync(query.OrderId)
            ?? throw new InvalidOperationException("Order not found");

        var total = order.Items.Count == 0 ? null : order.GetTotal();

        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            PaymentType = order.PaymentType,
            Status = order.Status,
            Items = order
                .Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                })
                .ToList(),
            Total = total,
        };
    }
}
