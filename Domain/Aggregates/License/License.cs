using Domain.Common;

namespace Domain.Aggregates.License;

public class License : AggregateRoot
{
    private License()
    {
    }

    public Guid? OwnerId { get; private set; }
    public ApplicationUser? Owner { get; set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime ValidFrom { get; private set; } = DateTime.UtcNow;
    public DateTime ValidTo { get; private set; } = DateTime.UtcNow;

    public static License Create(string name, DateTime validFrom, DateTime validTo)
    {
        var license = new License
        {
            Name = name,
            ValidFrom = validFrom,
            ValidTo = validTo
        };

        return license;
    }

    public void AssignOwner(Guid ownerId)
    {
        OwnerId = ownerId;
    }
}
