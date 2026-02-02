using Order.Dtos;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.Basket;

public class GetBasketByIdQuery : IQuery<BasketDto>
{
    public Guid BasketId { get; set; }
}

public class GetBasketByIdQueryHandler(IRepository<Domain.Aggregates.Basket> basketRepository)
    : IQueryHandler<GetBasketByIdQuery, BasketDto>
{
    public async Task<BasketDto> Handle(
        GetBasketByIdQuery query,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var basket =
            await basketRepository.GetByIdAsync(query.BasketId)
            ?? throw new InvalidOperationException("Basket not found");

            var total = basket.Items.Count == 0 ? null : basket.GetTotal();

            return new BasketDto
            {
                Id = basket.Id,
                CustomerId = basket.CustomerId,
                Items = basket
                    .Items.Select(i => new BasketItemDto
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
        catch (Exception ex)
        {
            // Log the exception (logging mechanism not shown here)
            return new BasketDto
            {
                Id = Guid.Empty,
                CustomerId = null,
                Items = new List<BasketItemDto>(),
                Total = null,
            };
        }
    }
}
