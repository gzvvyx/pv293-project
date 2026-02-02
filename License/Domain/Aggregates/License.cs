using License.Domain.Enums;
using License.Domain.ValueObjects;
using Shared.Core.Domain;
using Shared.Core.Domain.DomainEvents;

namespace License.Domain.Aggregates;

public class License : AggregateRoot
{
    private License() { }

    public Guid? OwnerId { get; private set; }
    public Guid ProductId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime ValidFrom { get; private set; } = DateTime.UtcNow;
    public DateTime ValidTo { get; private set; } = DateTime.UtcNow;
    public LicenseType LicenseType { get; private set; } = LicenseType.Internal;
    public LicenseStatus LicenseStatus { get; private set; } = LicenseStatus.Inactive;
    public List<Key> Keys { get; } = new();

    public static License Create(
        Guid? ownerId,
        Guid productId,
        string name,
        DateTime validFrom,
        DateTime validTo
    )
    {
        var license = new License
        {
            OwnerId = ownerId,
            ProductId = productId,
            Name = name,
            ValidFrom = validFrom,
            ValidTo = validTo,
            LicenseType = LicenseType.Internal,
            LicenseStatus = LicenseStatus.Inactive,
        };

        return license;
    }

    public void AssignOwner(Guid ownerId)
    {
        OwnerId = ownerId;

        RaiseDomainEvent(new LicenseAssignedToOwner { LicenseId = Id, OwnerId = ownerId });
    }

    public void KeyFromString(string value)
    {
        var key = Key.Create(value);
        Keys.Add(key);
    }

    public Guid GenerateKey()
    {
        var key = Key.Create();
        Keys.Add(key);
        RaiseDomainEvent(new KeyGenerated { LicenseId = Id, KeyId = key.Id });
        return key.Id;
    }

    public void Activate()
    {
        LicenseStatus = LicenseStatus.Active;
        RaiseDomainEvent(new LicenseActivated { LicenseId = Id });
    }

    public void Deactivate()
    {
        LicenseStatus = LicenseStatus.Inactive;
        RaiseDomainEvent(new LicenseDeactivated { LicenseId = Id });
    }

    public bool IsExpired()
    {
        RaiseDomainEvent(new LicenseExpirationChecked { LicenseId = Id });
        return DateTime.UtcNow > ValidTo;
    }

    public void RaiseCustomerNotifiedAboutLicenseExpiration()
    {
        RaiseDomainEvent(new CustomerNotifiedAboutLicenseExpiration());
    }

    public void RaiseKeyObtainedFromPublisher()
    {
        RaiseDomainEvent(new KeyObtainedFromPublisher());
    }

    public void RaiseLicenseRenewalRequested()
    {
        RaiseDomainEvent(new LicenseRenewalRequested { ProductId = ProductId });
    }
}
