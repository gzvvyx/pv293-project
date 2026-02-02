using Order.Domain.Aggregates;
using Order.Domain.Enums;
using Order.Domain.ValueObjects.Money;
using Order.Features.Basket;
using Order.Features.Orders;
using Shared.Core.Domain.Repositories;

namespace Order.Tests;

public class OrderDomainTests
{
    [Fact]
    public void Basket_AddProduct_AddsNewItemAndCalculatesTotal()
    {
        var basket = Domain.Aggregates.Basket.Create();
        var product = Product.Create("Product A", "Desc", Money.Create(10, "EUR"));

        basket.AddProduct(product, 2);

        Assert.Single(basket.Items);
        Assert.Equal(2, basket.Items.First().Quantity);
        Assert.Equal(Money.Create(20, "EUR"), basket.GetTotal());
    }

    [Fact]
    public void Basket_AddProduct_IncrementsExistingItemQuantity()
    {
        var basket = Domain.Aggregates.Basket.Create();
        var product = Product.Create("Product A", "Desc", Money.Create(10, "EUR"));

        basket.AddProduct(product, 1);
        basket.AddProduct(product, 3);

        var item = basket.Items.Single();
        Assert.Equal(4, item.Quantity);
    }

    [Fact]
    public void Order_MarkAsPaid_SetsStatusAndRaisesOrderPaid()
    {
        var orderItem = OrderItem.Create(Guid.NewGuid(), "Product A", Money.Create(5, "EUR"), 2);
        var order = OrderAggregate.Create(Guid.NewGuid(), new[] { orderItem }, "Card");

        order.MarkAsPaid();

        Assert.Equal(OrderStatus.Paid, order.Status);
        var paidEvent = order
            .DomainEvents.OfType<Shared.Core.Domain.DomainEvents.OrderPaid>()
            .Single();
        Assert.Equal(order.Id, paidEvent.OrderId);
        Assert.Equal(order.CustomerId, paidEvent.CustomerId);
        Assert.Single(paidEvent.Items);
        Assert.Equal(2, paidEvent.Items[0].Quantity);
    }

    [Fact]
    public async Task PlaceOrderCommand_CreatesOrderFromBasket()
    {
        var basketRepo = new InMemoryRepository<Domain.Aggregates.Basket>();
        var orderRepo = new InMemoryRepository<OrderAggregate>();

        var basket = Domain.Aggregates.Basket.Create();
        var product = Product.Create("Product A", "Desc", Money.Create(15, "EUR"));
        basket.AddProduct(product, 1);
        basketRepo.Add(basket);

        var handler = new PlaceOrderCommandHandler(basketRepo, orderRepo);
        var orderId = await handler.Handle(
            new PlaceOrderCommand
            {
                BasketId = basket.Id,
                CustomerId = Guid.NewGuid(),
                PaymentType = "Card",
            },
            CancellationToken.None
        );

        var createdOrder = await orderRepo.GetByIdAsync(orderId);
        Assert.NotNull(createdOrder);
        Assert.Equal(OrderStatus.Placed, createdOrder!.Status);
        Assert.Single(createdOrder.Items);
    }

    private sealed class InMemoryRepository<TEntity> : IRepository<TEntity>
        where TEntity : class
    {
        private readonly List<TEntity> _entities = [];

        public void Add(TEntity entity) => _entities.Add(entity);

        public void AddRange(IEnumerable<TEntity> entities) => _entities.AddRange(entities);

        public Task<bool> AnyAsync(
            Ardalis.Specification.ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default
        ) => throw new NotSupportedException();

        public Task<int> CountAsync(
            Ardalis.Specification.ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default
        ) => throw new NotSupportedException();

        public Task<IEnumerable<TEntity>> FindAsync(
            System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate
        ) => Task.FromResult(_entities.Where(predicate.Compile()));

        public Task<IEnumerable<TEntity>> GetAllAsync() =>
            Task.FromResult<IEnumerable<TEntity>>(_entities);

        public Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<TEntity>>(_entities);

        public Task<TEntity?> GetByIdAsync(Guid id)
        {
            var entity = _entities.FirstOrDefault(e =>
                (Guid)e!.GetType().GetProperty("Id")!.GetValue(e)! == id
            );
            return Task.FromResult(entity);
        }

        public Task<TEntity?> SingleOrDefaultAsync(
            System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate
        ) => Task.FromResult(_entities.SingleOrDefault(predicate.Compile()));

        public void Remove(TEntity entity) => _entities.Remove(entity);

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            foreach (var e in entities.ToList())
                _entities.Remove(e);
        }

        public void Update(TEntity entity)
        {
            Remove(entity);
            Add(entity);
        }

        public Task<TEntity?> FirstOrDefaultAsync(
            Ardalis.Specification.ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default
        ) => throw new NotSupportedException();

        public Task<IEnumerable<TEntity>> ListAsync(
            Ardalis.Specification.ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default
        ) => throw new NotSupportedException();

        public Task<TResult?> FirstOrDefaultAsync<TResult>(
            Ardalis.Specification.ISpecification<TEntity, TResult> specification,
            CancellationToken cancellationToken = default
        ) => throw new NotSupportedException();

        public Task<IEnumerable<TResult>> ListAsync<TResult>(
            Ardalis.Specification.ISpecification<TEntity, TResult> specification,
            CancellationToken cancellationToken = default
        ) => throw new NotSupportedException();

        public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
