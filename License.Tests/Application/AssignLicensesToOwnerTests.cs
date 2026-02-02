using FluentAssertions;
using License.Features.AssignLicensesToOwner;
using NSubstitute;
using Shared.Core.Domain;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Application;

public class AssignLicensesToOwnerTests
{
    private readonly ICurrentUser _currentUser;
    private readonly AssignLicensesToCurrentUserCommandHandler _handler;
    private readonly IRepository<LicenseAggregate> _licenseRepository;

    public AssignLicensesToOwnerTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _currentUser = Substitute.For<ICurrentUser>();
        _handler = new AssignLicensesToCurrentUserCommandHandler(_currentUser, _licenseRepository);
    }

    [Fact]
    public async Task Handle_WithValidLicenseIds_ShouldAssignOwnerToAllLicenses()
    {
        // Arrange
        var currentUserId = Guid.NewGuid();
        var license1 = LicenseAggregate.Create(
            Guid.Empty,
            Guid.NewGuid(),
            "License 1",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        var license2 = LicenseAggregate.Create(
            Guid.Empty,
            Guid.NewGuid(),
            "License 2",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        var license3 = LicenseAggregate.Create(
            Guid.Empty,
            Guid.NewGuid(),
            "License 3",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );

        var licenseIds = new List<Guid> { license1.Id, license2.Id, license3.Id };

        _currentUser.UserId.Returns(currentUserId);
        _licenseRepository.GetByIdAsync(license1.Id).Returns(license1);
        _licenseRepository.GetByIdAsync(license2.Id).Returns(license2);
        _licenseRepository.GetByIdAsync(license3.Id).Returns(license3);

        var command = new AssignLicensesToOwnerCommand { LicenseIds = licenseIds };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.LicenseIds.Should().BeEquivalentTo(licenseIds);

        license1.OwnerId.Should().Be(currentUserId);
        license2.OwnerId.Should().Be(currentUserId);
        license3.OwnerId.Should().Be(currentUserId);

        await _licenseRepository.Received(3).GetByIdAsync(Arg.Any<Guid>());
    }

    [Fact]
    public async Task Handle_WithNonExistentLicense_ShouldThrowEntityNotFoundException()
    {
        // Arrange
        var licenseId = Guid.NewGuid();
        _currentUser.UserId.Returns(Guid.NewGuid());
        _licenseRepository.GetByIdAsync(licenseId).Returns((LicenseAggregate?)null);

        var command = new AssignLicensesToOwnerCommand
        {
            LicenseIds = new List<Guid> { licenseId },
        };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<EntityNotFoundException>()
            .WithMessage($"License with ID '{licenseId}' was not found.");
    }

    [Fact]
    public async Task Handle_WithEmptyLicenseIdsList_ShouldReturnEmptyResponse()
    {
        // Arrange
        _currentUser.UserId.Returns(Guid.NewGuid());
        var command = new AssignLicensesToOwnerCommand { LicenseIds = new List<Guid>() };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.LicenseIds.Should().BeEmpty();
        await _licenseRepository.DidNotReceive().GetByIdAsync(Arg.Any<Guid>());
    }

    [Fact]
    public async Task Handle_ShouldRaiseLicenseAssignedToOwnerDomainEvent()
    {
        // Arrange
        var currentUserId = Guid.NewGuid();
        var license = LicenseAggregate.Create(
            Guid.Empty,
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );
        license.ClearDomainEvents(); // Clear creation events

        _currentUser.UserId.Returns(currentUserId);
        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var command = new AssignLicensesToOwnerCommand
        {
            LicenseIds = new List<Guid> { license.Id },
        };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        license.DomainEvents.Should().HaveCount(1);
        var domainEvent = license.DomainEvents.First();
        domainEvent.Should().BeOfType<LicenseAssignedToOwner>();
    }
}
