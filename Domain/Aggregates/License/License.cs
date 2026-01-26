using Domain.Common;

namespace Domain.Aggregates.License;

public class License : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
}
