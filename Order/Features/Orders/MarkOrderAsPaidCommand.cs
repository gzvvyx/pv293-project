using Order.Domain.Aggregates;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.Orders;

public class MarkOrderAsPaidCommand : ICommand
{
    public Guid OrderId { get; set; }
}

public class MarkOrderAsPaidCommandHandler(IRepository<OrderAggregate> orderRepository)
    : ICommandHandler<MarkOrderAsPaidCommand>
{
    public async Task Handle(MarkOrderAsPaidCommand command, CancellationToken cancellationToken)
    {
        var order =
            await orderRepository.GetByIdAsync(command.OrderId)
            ?? throw new InvalidOperationException("Order not found");

        order.MarkAsPaid();
        orderRepository.Update(order);
        await orderRepository.SaveChangesAsync(cancellationToken);
    }
}
