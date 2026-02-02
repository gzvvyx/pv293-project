using FluentAssertions;
using License.Domain.Enums;
using License.Features.ActivateLicense;
using NSubstitute;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Application;

public class ActivateLicenseTests
{
    private readonly ActivateLicenseCommandHandler _handler;
    private readonly IRepository<LicenseAggregate> _licenseRepository;

    public ActivateLicenseTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _handler = new ActivateLicenseCommandHandler(_licenseRepository);
    }

    [Fact]
    public async Task Handle_WithValidLicenseId_ShouldActivateLicenseAndReturnResponse()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new ActivateLicenseCommand { LicenseId = license.Id };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.LicenseId.Should().Be(license.Id);

        license.LicenseStatus.Should().Be(LicenseStatus.Active);

        await _licenseRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNonExistentLicense_ShouldThrowEntityNotFoundException()
    {
        // Arrange
        var licenseId = Guid.NewGuid();
        _licenseRepository.GetByIdAsync(licenseId).Returns((LicenseAggregate?)null);

        var command = new ActivateLicenseCommand { LicenseId = licenseId };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<EntityNotFoundException>()
            .WithMessage($"License with ID '{licenseId}' was not found.");
    }

    [Fact]
    public async Task Handle_ShouldRaiseLicenseActivatedDomainEvent()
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

        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new ActivateLicenseCommand { LicenseId = license.Id };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        license.DomainEvents.Should().HaveCount(1);
        var domainEvent = license.DomainEvents.First() as LicenseActivated;
        domainEvent.Should().NotBeNull();
        domainEvent!.LicenseId.Should().Be(license.Id);
    }

    [Fact]
    public async Task Handle_WhenLicenseAlreadyActive_ShouldStillSetStatusToActive()
    {
        // Arrange
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.Activate(); // Activate once
        license.ClearDomainEvents();

        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new ActivateLicenseCommand { LicenseId = license.Id };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        license.LicenseStatus.Should().Be(LicenseStatus.Active);
        license.DomainEvents.Should().HaveCount(1); // New event should be raised
    }
}
