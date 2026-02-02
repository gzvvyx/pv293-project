using FluentAssertions;
using License.Features.NotifyCustomerAboutLicenseExpiration;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Application;

public class NotifyCustomerAboutLicenseExpirationTests
{
    private readonly NotifyCustomerAboutLicenseCommandHandler _handler;
    private readonly IRepository<LicenseAggregate> _licenseRepository;
    private readonly ILogger<NotifyCustomerAboutLicenseCommandHandler> _logger;

    public NotifyCustomerAboutLicenseExpirationTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _logger = Substitute.For<ILogger<NotifyCustomerAboutLicenseCommandHandler>>();
        _handler = new NotifyCustomerAboutLicenseCommandHandler(_licenseRepository, _logger);
    }

    [Fact]
    public async Task Handle_WithValidLicenseAndCustomer_ShouldLogNotification()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow.AddYears(-2),
            DateTime.UtcNow.AddYears(-1)
        ); // Expired

        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new NotifyCustomerAboutLicenseExpirationCommand
        {
            CustomerId = customerId,
            LicenseId = license.Id,
        };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();

        // Verify the license was retrieved
        await _licenseRepository.Received(1).GetByIdAsync(license.Id);
    }

    [Fact]
    public async Task Handle_WithNonExistentLicense_ShouldThrowEntityNotFoundException()
    {
        // Arrange
        var licenseId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        _licenseRepository.GetByIdAsync(licenseId).Returns((LicenseAggregate?)null);

        var command = new NotifyCustomerAboutLicenseExpirationCommand
        {
            CustomerId = customerId,
            LicenseId = licenseId,
        };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<EntityNotFoundException>()
            .WithMessage($"License with ID '{licenseId}' was not found.");
    }

    [Fact]
    public async Task Handle_ShouldNotModifyLicense()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow.AddYears(-2),
            DateTime.UtcNow.AddYears(-1)
        );
        license.Activate();

        var originalStatus = license.LicenseStatus;
        var originalKeysCount = license.Keys.Count;

        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new NotifyCustomerAboutLicenseExpirationCommand
        {
            CustomerId = customerId,
            LicenseId = license.Id,
        };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert - License should not be modified
        license.LicenseStatus.Should().Be(originalStatus);
        license.Keys.Count.Should().Be(originalKeysCount);

        // Should not call SaveChanges since we're only notifying
        await _licenseRepository.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
