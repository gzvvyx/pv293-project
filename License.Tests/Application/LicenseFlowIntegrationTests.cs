using FluentAssertions;
using License.Domain.Enums;
using License.Features.ActivateLicense;
using License.Features.AssignLicensesToOwner;
using License.Features.CheckLicenseExpiration;
using License.Features.DeactivateLicense;
using License.Features.DomainEventHandlers;
using License.Features.GenerateKey;
using License.Features.NotifyCustomerAboutLicenseExpiration;
using MediatR;
using NSubstitute;
using Shared.Core.Domain;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Repositories;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Application;

/// <summary>
///     Integration tests that verify the complete flow of license operations and event handlers.
///     These tests simulate real-world scenarios where commands trigger domain events which in turn trigger other
///     commands.
/// </summary>
public class LicenseFlowIntegrationTests
{
    private readonly ICurrentUser _currentUser;
    private readonly IRepository<LicenseAggregate> _licenseRepository;

    public LicenseFlowIntegrationTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _currentUser = Substitute.For<ICurrentUser>();
    }

    [Fact]
    public async Task CompleteFlow_AssignOwnerThenGenerateKeyThenActivate_ShouldWorkCorrectly()
    {
        // This test simulates the complete flow:
        // 1. Assign license to owner (raises LicenseAssignedToOwner event)
        // 2. Event handler triggers GenerateKey command
        // 3. GenerateKey raises KeyGenerated event
        // 4. Event handler triggers ActivateLicense command
        // 5. License becomes Active

        // Arrange
        var ownerId = Guid.NewGuid();
        var license = LicenseAggregate.Create(
            Guid.Empty,
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );

        _currentUser.UserId.Returns(ownerId);
        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var mediator = Substitute.For<IMediator>();

        // Step 1: Assign licenses to owner
        var assignHandler = new AssignLicensesToCurrentUserCommandHandler(
            _currentUser,
            _licenseRepository
        );
        var assignCommand = new AssignLicensesToOwnerCommand
        {
            LicenseIds = new List<Guid> { license.Id },
        };

        await assignHandler.Handle(assignCommand, CancellationToken.None);

        // Assert after assignment
        license.OwnerId.Should().Be(ownerId);
        license.LicenseStatus.Should().Be(LicenseStatus.Inactive);
        license.Keys.Should().BeEmpty();

        var assignEvent = license.DomainEvents.OfType<LicenseAssignedToOwner>().FirstOrDefault();
        assignEvent.Should().NotBeNull();

        // Step 2: Simulate event handler for LicenseAssignedToOwner
        var assignEventHandler = new LicenseAssignedToOwnerHandler(mediator, _licenseRepository);
        await assignEventHandler.Handle(assignEvent!, CancellationToken.None);

        // Verify GenerateKeyCommand was triggered
        await mediator
            .Received(1)
            .Send(
                Arg.Is<GenerateKeyCommand>(cmd => cmd.LicenseId == license.Id),
                Arg.Any<CancellationToken>()
            );

        // Step 3: Execute GenerateKey command
        license.ClearDomainEvents();
        var generateKeyHandler = new GenerateKeyCommandHandler(mediator, _licenseRepository);
        var generateKeyCommand = new GenerateKeyCommand { LicenseId = license.Id };

        var keyResponse = await generateKeyHandler.Handle(
            generateKeyCommand,
            CancellationToken.None
        );

        // Assert after key generation
        license.Keys.Should().HaveCount(1);
        license.Keys.First().Id.Should().Be(keyResponse.GeneratedKeyId);
        license.LicenseStatus.Should().Be(LicenseStatus.Inactive); // Still inactive

        var keyEvent = license.DomainEvents.OfType<KeyGenerated>().FirstOrDefault();
        keyEvent.Should().NotBeNull();

        // Step 4: Simulate event handler for KeyGenerated
        var keyGeneratedHandler = new KeyGeneratedHandler(mediator);
        await keyGeneratedHandler.Handle(keyEvent!, CancellationToken.None);

        // Verify ActivateLicenseCommand was triggered
        await mediator
            .Received(1)
            .Send(
                Arg.Is<ActivateLicenseCommand>(cmd => cmd.LicenseId == license.Id),
                Arg.Any<CancellationToken>()
            );

        // Step 5: Execute ActivateLicense command
        license.ClearDomainEvents();
        var activateHandler = new ActivateLicenseCommandHandler(_licenseRepository);
        var activateCommand = new ActivateLicenseCommand { LicenseId = license.Id };

        await activateHandler.Handle(activateCommand, CancellationToken.None);

        // Final assertions
        license.LicenseStatus.Should().Be(LicenseStatus.Active);
        license.OwnerId.Should().Be(ownerId);
        license.Keys.Should().HaveCount(1);

        var activateEvent = license.DomainEvents.OfType<LicenseActivated>().FirstOrDefault();
        activateEvent.Should().NotBeNull();
    }

    [Fact]
    public async Task ExpirationFlow_ExpiredLicense_ShouldDeactivateAndNotify()
    {
        // This test simulates the expiration check flow:
        // 1. Check if license is expired
        // 2. If expired, deactivate license
        // 3. Notify customer about expiration

        // Arrange
        var customerId = Guid.NewGuid();
        var license = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Expired License",
            DateTime.UtcNow.AddYears(-2),
            DateTime.UtcNow.AddYears(-1)
        ); // Expired
        license.Activate(); // Start as active

        _currentUser.UserId.Returns(customerId);
        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var mediator = Substitute.For<IMediator>();

        // Step 1: Check license expiration
        var checkExpirationHandler = new ExpireLicenseCommandHandler(
            mediator,
            _licenseRepository,
            _currentUser
        );
        var checkCommand = new CheckLicenseExpirationCommand { LicenseId = license.Id };

        var checkResponse = await checkExpirationHandler.Handle(
            checkCommand,
            CancellationToken.None
        );

        // Assert
        checkResponse.LicenseExpired.Should().BeTrue();

        // Verify both deactivate and notify commands were sent
        await mediator
            .Received(1)
            .Send(
                Arg.Is<DeactivateLicenseCommand>(cmd => cmd.LicenseId == license.Id),
                Arg.Any<CancellationToken>()
            );

        await mediator
            .Received(1)
            .Send(
                Arg.Is<NotifyCustomerAboutLicenseExpirationCommand>(cmd =>
                    cmd.LicenseId == license.Id && cmd.CustomerId == customerId
                ),
                Arg.Any<CancellationToken>()
            );

        // Step 2: Execute deactivate command
        license.ClearDomainEvents();
        var deactivateHandler = new DeactivateLicenseCommandHandler(_licenseRepository);
        var deactivateCommand = new DeactivateLicenseCommand { LicenseId = license.Id };

        await deactivateHandler.Handle(deactivateCommand, CancellationToken.None);

        // Final assertion
        license.LicenseStatus.Should().Be(LicenseStatus.Inactive);
    }

    [Fact]
    public async Task MultiLicenseFlow_AssignMultipleLicenses_ShouldProcessAll()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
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

        _currentUser.UserId.Returns(ownerId);
        _licenseRepository.GetByIdAsync(license1.Id).Returns(license1);
        _licenseRepository.GetByIdAsync(license2.Id).Returns(license2);
        _licenseRepository.GetByIdAsync(license3.Id).Returns(license3);

        // Act: Assign all licenses
        var assignHandler = new AssignLicensesToCurrentUserCommandHandler(
            _currentUser,
            _licenseRepository
        );
        var assignCommand = new AssignLicensesToOwnerCommand
        {
            LicenseIds = new List<Guid> { license1.Id, license2.Id, license3.Id },
        };

        await assignHandler.Handle(assignCommand, CancellationToken.None);

        // Assert: All licenses should be assigned
        license1.OwnerId.Should().Be(ownerId);
        license2.OwnerId.Should().Be(ownerId);
        license3.OwnerId.Should().Be(ownerId);

        // Each license should have raised an event
        license1.DomainEvents.OfType<LicenseAssignedToOwner>().Should().HaveCount(1);
        license2.DomainEvents.OfType<LicenseAssignedToOwner>().Should().HaveCount(1);
        license3.DomainEvents.OfType<LicenseAssignedToOwner>().Should().HaveCount(1);
    }

    [Fact]
    public async Task ActivationCycle_ActivateDeactivateActivate_ShouldWorkCorrectly()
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

        var activateHandler = new ActivateLicenseCommandHandler(_licenseRepository);
        var deactivateHandler = new DeactivateLicenseCommandHandler(_licenseRepository);

        // Initial state
        license.LicenseStatus.Should().Be(LicenseStatus.Inactive);

        // Act: Activate
        await activateHandler.Handle(
            new ActivateLicenseCommand { LicenseId = license.Id },
            CancellationToken.None
        );
        license.LicenseStatus.Should().Be(LicenseStatus.Active);

        // Act: Deactivate
        await deactivateHandler.Handle(
            new DeactivateLicenseCommand { LicenseId = license.Id },
            CancellationToken.None
        );
        license.LicenseStatus.Should().Be(LicenseStatus.Inactive);

        // Act: Activate again
        await activateHandler.Handle(
            new ActivateLicenseCommand { LicenseId = license.Id },
            CancellationToken.None
        );
        license.LicenseStatus.Should().Be(LicenseStatus.Active);

        // Verify SaveChanges was called for each operation
        await _licenseRepository.Received(3).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GenerateMultipleKeys_ShouldAllBeUnique()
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

        var mediator = Substitute.For<IMediator>();
        var generateKeyHandler = new GenerateKeyCommandHandler(mediator, _licenseRepository);

        // Act: Generate multiple keys
        var keyId1 = await generateKeyHandler.Handle(
            new GenerateKeyCommand { LicenseId = license.Id },
            CancellationToken.None
        );
        var keyId2 = await generateKeyHandler.Handle(
            new GenerateKeyCommand { LicenseId = license.Id },
            CancellationToken.None
        );
        var keyId3 = await generateKeyHandler.Handle(
            new GenerateKeyCommand { LicenseId = license.Id },
            CancellationToken.None
        );

        // Assert
        license.Keys.Should().HaveCount(3);

        var keyIds = new[] { keyId1.GeneratedKeyId, keyId2.GeneratedKeyId, keyId3.GeneratedKeyId };
        keyIds.Should().OnlyHaveUniqueItems();

        var keyValues = license.Keys.Select(k => k.Value).ToList();
        keyValues.Should().OnlyHaveUniqueItems();

        // Verify each key generation raised an event
        license.DomainEvents.OfType<KeyGenerated>().Should().HaveCount(3);
    }
}
