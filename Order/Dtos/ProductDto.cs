using Order.Domain.ValueObjects.Money;

namespace Order.Dtos;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public required Money Price { get; set; }
}
