using FluentAssertions;
using License.Features.GenerateKey;
using MediatR;
using NSubstitute;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Application;

public class GenerateKeyTests
{
    private readonly GenerateKeyCommandHandler _handler;
    private readonly IRepository<LicenseAggregate> _licenseRepository;
    private readonly IMediator _mediator;

    public GenerateKeyTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _mediator = Substitute.For<IMediator>();
        _handler = new GenerateKeyCommandHandler(_mediator, _licenseRepository);
    }

    [Fact]
    public async Task Handle_WithValidLicenseId_ShouldGenerateKeyAndReturnResponse()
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

        var command = new GenerateKeyCommand { LicenseId = license.Id };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.GeneratedKeyId.Should().NotBeEmpty();

        license.Keys.Should().HaveCount(1);
        license.Keys.First().Id.Should().Be(response.GeneratedKeyId);
        license.Keys.First().Value.Should().NotBeNullOrEmpty();

        await _licenseRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNonExistentLicense_ShouldThrowEntityNotFoundException()
    {
        // Arrange
        var licenseId = Guid.NewGuid();
        _licenseRepository.GetByIdAsync(licenseId).Returns((LicenseAggregate?)null);

        var command = new GenerateKeyCommand { LicenseId = licenseId };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<EntityNotFoundException>()
            .WithMessage($"License with ID '{licenseId}' was not found.");
    }

    [Fact]
    public async Task Handle_ShouldRaiseKeyGeneratedDomainEvent()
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

        var command = new GenerateKeyCommand { LicenseId = license.Id };

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        license.DomainEvents.Should().HaveCount(1);
        var domainEvent = license.DomainEvents.First() as KeyGenerated;
        domainEvent.Should().NotBeNull();
        domainEvent!.LicenseId.Should().Be(license.Id);
        domainEvent.KeyId.Should().Be(response.GeneratedKeyId);
    }

    [Fact]
    public async Task Handle_WithMultipleKeysGenerated_ShouldAddAllKeys()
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

        // Act
        var response1 = await _handler.Handle(
            new GenerateKeyCommand { LicenseId = license.Id },
            CancellationToken.None
        );
        var response2 = await _handler.Handle(
            new GenerateKeyCommand { LicenseId = license.Id },
            CancellationToken.None
        );
        var response3 = await _handler.Handle(
            new GenerateKeyCommand { LicenseId = license.Id },
            CancellationToken.None
        );

        // Assert
        license.Keys.Should().HaveCount(3);
        license
            .Keys.Select(k => k.Id)
            .Should()
            .Contain(
                new[]
                {
                    response1.GeneratedKeyId,
                    response2.GeneratedKeyId,
                    response3.GeneratedKeyId,
                }
            );
        license.Keys.Select(k => k.Id).Should().OnlyHaveUniqueItems();
        license.Keys.Select(k => k.Value).Should().OnlyHaveUniqueItems();
    }
}
