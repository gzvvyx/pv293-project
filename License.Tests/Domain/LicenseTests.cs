using FluentAssertions;
using License.Domain.Enums;
using Shared.Core.Domain.DomainEvents;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Domain;

public class LicenseTests
{
    [Fact]
    public void Create_ShouldCreateLicenseWithCorrectProperties()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var name = "Test License";
        var validFrom = DateTime.UtcNow;
        var validTo = DateTime.UtcNow.AddYears(1);

        // Act
        var license = LicenseAggregate.Create(ownerId, Guid.NewGuid(), name, validFrom, validTo);

        // Assert
        license.Should().NotBeNull();
        license.OwnerId.Should().Be(ownerId);
        license.Name.Should().Be(name);
        license.ValidFrom.Should().Be(validFrom);
        license.ValidTo.Should().Be(validTo);
        license.LicenseType.Should().Be(LicenseType.Internal);
        license.LicenseStatus.Should().Be(LicenseStatus.Inactive);
        license.Keys.Should().BeEmpty();
    }

    [Fact]
    public void AssignOwner_ShouldUpdateOwnerIdAndRaiseDomainEvent()
    {
        // Arrange
        var initialOwnerId = Guid.NewGuid();
        var newOwnerId = Guid.NewGuid();
        var license = LicenseAggregate.Create(
            initialOwnerId,
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.ClearDomainEvents();

        // Act
        license.AssignOwner(newOwnerId);

        // Assert
        license.OwnerId.Should().Be(newOwnerId);
        license.DomainEvents.Should().HaveCount(1);
        license.DomainEvents.First().Should().BeOfType<LicenseAssignedToOwner>();
        var domainEvent = license.DomainEvents.First() as LicenseAssignedToOwner;
        domainEvent!.LicenseId.Should().Be(license.Id);
        domainEvent.OwnerId.Should().Be(newOwnerId);
    }

    [Fact]
    public void GenerateKey_ShouldAddKeyToKeysListAndRaiseDomainEvent()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.ClearDomainEvents();

        // Act
        var keyId = license.GenerateKey();

        // Assert
        license.Keys.Should().HaveCount(1);
        license.Keys.First().Id.Should().Be(keyId);
        license.Keys.First().Value.Should().NotBeNullOrEmpty();
        license.Keys.First().Value.Should().HaveLength(32); // GUID without dashes in uppercase
        license.DomainEvents.Should().HaveCount(1);
        license.DomainEvents.First().Should().BeOfType<KeyGenerated>();
        var domainEvent = license.DomainEvents.First() as KeyGenerated;
        domainEvent!.LicenseId.Should().Be(license.Id);
        domainEvent.KeyId.Should().Be(keyId);
    }

    [Fact]
    public void GenerateKey_MultipleTimes_ShouldAddMultipleKeys()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );

        // Act
        _ = license.GenerateKey();
        _ = license.GenerateKey();
        _ = license.GenerateKey();

        // Assert
        license.Keys.Should().HaveCount(3);
        license.Keys.Select(k => k.Id).Should().OnlyHaveUniqueItems();
        license.Keys.Select(k => k.Value).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void KeyFromString_ShouldAddKeyWithSpecifiedValue()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        var keyValue = "CUSTOM-KEY-VALUE-12345";

        // Act
        license.KeyFromString(keyValue);

        // Assert
        license.Keys.Should().HaveCount(1);
        license.Keys.First().Value.Should().Be(keyValue);
    }

    [Fact]
    public void KeyFromString_MultipleTimes_ShouldAddMultipleKeys()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );

        // Act
        license.KeyFromString("KEY-1");
        license.KeyFromString("KEY-2");
        license.KeyFromString("KEY-3");

        // Assert
        license.Keys.Should().HaveCount(3);
        license.Keys.Select(k => k.Value).Should().ContainInOrder("KEY-1", "KEY-2", "KEY-3");
    }

    [Fact]
    public void Activate_ShouldSetStatusToActiveAndRaiseDomainEvent()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.ClearDomainEvents();

        // Act
        license.Activate();

        // Assert
        license.LicenseStatus.Should().Be(LicenseStatus.Active);
        license.DomainEvents.Should().HaveCount(1);
        license.DomainEvents.First().Should().BeOfType<LicenseActivated>();
        var domainEvent = license.DomainEvents.First() as LicenseActivated;
        domainEvent!.LicenseId.Should().Be(license.Id);
    }

    [Fact]
    public void Deactivate_ShouldSetStatusToInactiveAndRaiseDomainEvent()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.Activate();
        license.ClearDomainEvents();

        // Act
        license.Deactivate();

        // Assert
        license.LicenseStatus.Should().Be(LicenseStatus.Inactive);
        license.DomainEvents.Should().HaveCount(1);
        license.DomainEvents.First().Should().BeOfType<LicenseDeactivated>();
        var domainEvent = license.DomainEvents.First() as LicenseDeactivated;
        domainEvent!.LicenseId.Should().Be(license.Id);
    }

    [Fact]
    public void IsExpired_WhenValidToIsInFuture_ShouldReturnFalse()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.ClearDomainEvents();

        // Act
        var isExpired = license.IsExpired();

        // Assert
        isExpired.Should().BeFalse();
        license.DomainEvents.Should().HaveCount(1);
        license.DomainEvents.First().Should().BeOfType<LicenseExpirationChecked>();
    }

    [Fact]
    public void IsExpired_WhenValidToIsInPast_ShouldReturnTrue()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow.AddYears(-2),
            DateTime.UtcNow.AddYears(-1)
        );
        license.ClearDomainEvents();

        // Act
        var isExpired = license.IsExpired();

        // Assert
        isExpired.Should().BeTrue();
        license.DomainEvents.Should().HaveCount(1);
        license.DomainEvents.First().Should().BeOfType<LicenseExpirationChecked>();
    }

    [Fact]
    public void IsExpired_WhenValidToIsJustAboutToExpire_ShouldReturnFalse()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow.AddDays(-30),
            DateTime.UtcNow.AddSeconds(5)
        ); // Valid for 5 more seconds

        // Act
        var isExpired = license.IsExpired();

        // Assert
        isExpired.Should().BeFalse();
    }

    [Fact]
    public void RaiseCustomerNotifiedAboutLicenseExpiration_ShouldRaiseDomainEvent()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.ClearDomainEvents();

        // Act
        license.RaiseCustomerNotifiedAboutLicenseExpiration();

        // Assert
        license.DomainEvents.Should().HaveCount(1);
        license.DomainEvents.First().Should().BeOfType<CustomerNotifiedAboutLicenseExpiration>();
    }

    [Fact]
    public void RaiseKeyObtainedFromPublisher_ShouldRaiseDomainEvent()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.ClearDomainEvents();

        // Act
        license.RaiseKeyObtainedFromPublisher();

        // Assert
        license.DomainEvents.Should().HaveCount(1);
        license.DomainEvents.First().Should().BeOfType<KeyObtainedFromPublisher>();
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllDomainEvents()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.Activate();
        license.GenerateKey();
        license.AssignOwner(Guid.NewGuid());

        // Act
        license.ClearDomainEvents();

        // Assert
        license.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void License_WhenCreated_ShouldHaveUniqueId()
    {
        // Arrange & Act
        var license1 = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "License 1",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        var license2 = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "License 2",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );

        // Assert
        license1.Id.Should().NotBe(Guid.Empty);
        license2.Id.Should().NotBe(Guid.Empty);
        license1.Id.Should().NotBe(license2.Id);
    }

    [Fact]
    public void License_ComplexScenario_ActivateGenerateKeysAndCheckExpiration()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var license = LicenseAggregate.Create(
            ownerId,
            Guid.NewGuid(),
            "Production License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddMonths(6)
        );

        // Act & Assert - Initial state
        license.LicenseStatus.Should().Be(LicenseStatus.Inactive);
        license.Keys.Should().BeEmpty();
        license.IsExpired().Should().BeFalse();

        // Act & Assert - Activate license
        license.Activate();
        license.LicenseStatus.Should().Be(LicenseStatus.Active);

        // Act & Assert - Generate keys
        _ = license.GenerateKey();
        _ = license.GenerateKey();
        license.Keys.Should().HaveCount(2);

        // Act & Assert - Add custom key
        license.KeyFromString("CUSTOM-LEGACY-KEY");
        license.Keys.Should().HaveCount(3);

        // Act & Assert - Reassign owner
        var newOwnerId = Guid.NewGuid();
        license.AssignOwner(newOwnerId);
        license.OwnerId.Should().Be(newOwnerId);

        // Assert - Domain events
        license.DomainEvents.Should().NotBeEmpty();
        license.DomainEvents.Should().Contain(e => e is LicenseActivated);
        license.DomainEvents.Should().Contain(e => e is KeyGenerated);
        license.DomainEvents.Should().Contain(e => e is LicenseAssignedToOwner);
    }
}
