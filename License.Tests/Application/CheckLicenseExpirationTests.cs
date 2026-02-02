using FluentAssertions;
using License.Features.CheckLicenseExpiration;
using License.Features.DeactivateLicense;
using License.Features.NotifyCustomerAboutLicenseExpiration;
using MediatR;
using NSubstitute;
using Shared.Core.Domain;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Application;

public class CheckLicenseExpirationTests
{
    private readonly ICurrentUser _currentUser;
    private readonly ExpireLicenseCommandHandler _handler;
    private readonly IRepository<LicenseAggregate> _licenseRepository;
    private readonly IMediator _mediator;

    public CheckLicenseExpirationTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _mediator = Substitute.For<IMediator>();
        _currentUser = Substitute.For<ICurrentUser>();
        _handler = new ExpireLicenseCommandHandler(_mediator, _licenseRepository, _currentUser);
    }

    [Fact]
    public async Task Handle_WithExpiredLicense_ShouldDeactivateAndNotifyCustomer()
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

        _currentUser.UserId.Returns(customerId);
        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new CheckLicenseExpirationCommand { LicenseId = license.Id };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.LicenseExpired.Should().BeTrue();

        // Verify deactivate command was sent
        await _mediator
            .Received(1)
            .Send(
                Arg.Is<DeactivateLicenseCommand>(cmd => cmd.LicenseId == license.Id),
                Arg.Any<CancellationToken>()
            );

        // Verify notification command was sent
        await _mediator
            .Received(1)
            .Send(
                Arg.Is<NotifyCustomerAboutLicenseExpirationCommand>(cmd =>
                    cmd.LicenseId == license.Id && cmd.CustomerId == customerId
                ),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Handle_WithValidLicense_ShouldNotDeactivateOrNotify()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        ); // Valid

        _currentUser.UserId.Returns(customerId);
        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new CheckLicenseExpirationCommand { LicenseId = license.Id };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.LicenseExpired.Should().BeFalse();

        // Verify no commands were sent
        await _mediator
            .DidNotReceive()
            .Send(Arg.Any<DeactivateLicenseCommand>(), Arg.Any<CancellationToken>());

        await _mediator
            .DidNotReceive()
            .Send(
                Arg.Any<NotifyCustomerAboutLicenseExpirationCommand>(),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Handle_WithNonExistentLicense_ShouldThrowEntityNotFoundException()
    {
        // Arrange
        var licenseId = Guid.NewGuid();
        _licenseRepository.GetByIdAsync(licenseId).Returns((LicenseAggregate?)null);

        var command = new CheckLicenseExpirationCommand { LicenseId = licenseId };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<EntityNotFoundException>()
            .WithMessage($"License with ID '{licenseId}' was not found.");
    }

    [Fact]
    public async Task Handle_ShouldRaiseLicenseExpirationCheckedDomainEvent()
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

        _currentUser.UserId.Returns(Guid.NewGuid());
        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new CheckLicenseExpirationCommand { LicenseId = license.Id };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        license.DomainEvents.Should().HaveCount(1);
        var domainEvent = license.DomainEvents.First() as LicenseExpirationChecked;
        domainEvent.Should().NotBeNull();
        domainEvent!.LicenseId.Should().Be(license.Id);
    }

    [Fact]
    public async Task Handle_WithLicenseExpiringToday_ShouldConsiderAsExpired()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        // License that expired exactly at current moment (UtcNow is already past ValidTo)
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow.AddYears(-1),
            DateTime.UtcNow.AddMilliseconds(-1)
        );

        _currentUser.UserId.Returns(customerId);
        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new CheckLicenseExpirationCommand { LicenseId = license.Id };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.LicenseExpired.Should().BeTrue();

        await _mediator
            .Received(1)
            .Send(Arg.Any<DeactivateLicenseCommand>(), Arg.Any<CancellationToken>());
    }
}
