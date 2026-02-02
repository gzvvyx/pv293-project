using FluentAssertions;
using License.Features.ActivateLicense;
using License.Features.DomainEventHandlers;
using MediatR;
using NSubstitute;
using Shared.Core.Domain.DomainEvents;

namespace License.Tests.Application;

/// <summary>
/// Tests for the domain event handler that triggers when a key is generated.
/// This handler is responsible for activating the license after a key has been generated.
/// </summary>
public class KeyGeneratedHandlerTests
{
    private readonly IMediator _mediator;
    private readonly KeyGeneratedHandler _handler;

    public KeyGeneratedHandlerTests()
    {
        _mediator = Substitute.For<IMediator>();
        _handler = new KeyGeneratedHandler(_mediator);
    }

    [Fact]
    public async Task Handle_ShouldSendActivateLicenseCommand()
    {
        // Arrange
        var licenseId = Guid.NewGuid();
        var keyId = Guid.NewGuid();

        var domainEvent = new KeyGenerated { LicenseId = licenseId, KeyId = keyId };

        // Act
        await _handler.Handle(domainEvent, CancellationToken.None);

        // Assert
        await _mediator
            .Received(1)
            .Send(
                Arg.Is<ActivateLicenseCommand>(cmd => cmd.LicenseId == licenseId),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Handle_WithMultipleEvents_ShouldSendMultipleActivateCommands()
    {
        // Arrange
        var licenseId1 = Guid.NewGuid();
        var licenseId2 = Guid.NewGuid();
        var licenseId3 = Guid.NewGuid();

        var event1 = new KeyGenerated { LicenseId = licenseId1, KeyId = Guid.NewGuid() };
        var event2 = new KeyGenerated { LicenseId = licenseId2, KeyId = Guid.NewGuid() };
        var event3 = new KeyGenerated { LicenseId = licenseId3, KeyId = Guid.NewGuid() };

        // Act
        await _handler.Handle(event1, CancellationToken.None);
        await _handler.Handle(event2, CancellationToken.None);
        await _handler.Handle(event3, CancellationToken.None);

        // Assert
        await _mediator
            .Received(3)
            .Send(Arg.Any<ActivateLicenseCommand>(), Arg.Any<CancellationToken>());

        await _mediator
            .Received(1)
            .Send(
                Arg.Is<ActivateLicenseCommand>(cmd => cmd.LicenseId == licenseId1),
                Arg.Any<CancellationToken>()
            );

        await _mediator
            .Received(1)
            .Send(
                Arg.Is<ActivateLicenseCommand>(cmd => cmd.LicenseId == licenseId2),
                Arg.Any<CancellationToken>()
            );

        await _mediator
            .Received(1)
            .Send(
                Arg.Is<ActivateLicenseCommand>(cmd => cmd.LicenseId == licenseId3),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Handle_ShouldRespectCancellationToken()
    {
        // Arrange
        var domainEvent = new KeyGenerated { LicenseId = Guid.NewGuid(), KeyId = Guid.NewGuid() };

        var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        // Act
        await _handler.Handle(domainEvent, cancellationToken);

        // Assert
        await _mediator
            .Received(1)
            .Send(
                Arg.Any<ActivateLicenseCommand>(),
                Arg.Is<CancellationToken>(ct => ct == cancellationToken)
            );
    }
}
