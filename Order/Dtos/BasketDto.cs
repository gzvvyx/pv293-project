using Order.Domain.ValueObjects.Money;

namespace Order.Dtos;

public class BasketItemDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public required Money UnitPrice { get; set; }
}

public class BasketDto
{
    public Guid Id { get; set; }
    public Guid? CustomerId { get; set; }
    public List<BasketItemDto> Items { get; set; } = [];
    public Money? Total { get; set; }
}
