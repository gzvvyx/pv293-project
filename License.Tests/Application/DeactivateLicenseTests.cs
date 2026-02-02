using FluentAssertions;
using License.Domain.Enums;
using License.Features.DeactivateLicense;
using NSubstitute;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Application;

public class DeactivateLicenseTests
{
    private readonly DeactivateLicenseCommandHandler _handler;
    private readonly IRepository<LicenseAggregate> _licenseRepository;

    public DeactivateLicenseTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _handler = new DeactivateLicenseCommandHandler(_licenseRepository);
    }

    [Fact]
    public async Task Handle_WithValidLicenseId_ShouldDeactivateLicenseAndReturnResponse()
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
        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new DeactivateLicenseCommand { LicenseId = license.Id };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.LicenseId.Should().Be(license.Id);

        license.LicenseStatus.Should().Be(LicenseStatus.Inactive);

        await _licenseRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNonExistentLicense_ShouldThrowEntityNotFoundException()
    {
        // Arrange
        var licenseId = Guid.NewGuid();
        _licenseRepository.GetByIdAsync(licenseId).Returns((LicenseAggregate?)null);

        var command = new DeactivateLicenseCommand { LicenseId = licenseId };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<EntityNotFoundException>()
            .WithMessage($"License with ID '{licenseId}' was not found.");
    }

    [Fact]
    public async Task Handle_ShouldRaiseLicenseDeactivatedDomainEvent()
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

        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new DeactivateLicenseCommand { LicenseId = license.Id };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        license.DomainEvents.Should().HaveCount(1);
        var domainEvent = license.DomainEvents.First() as LicenseDeactivated;
        domainEvent.Should().NotBeNull();
        domainEvent!.LicenseId.Should().Be(license.Id);
    }

    [Fact]
    public async Task Handle_WhenLicenseAlreadyInactive_ShouldStillSetStatusToInactive()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        // License starts as inactive
        license.ClearDomainEvents();

        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new DeactivateLicenseCommand { LicenseId = license.Id };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        license.LicenseStatus.Should().Be(LicenseStatus.Inactive);
        license.DomainEvents.Should().HaveCount(1); // New event should be raised
    }
}
