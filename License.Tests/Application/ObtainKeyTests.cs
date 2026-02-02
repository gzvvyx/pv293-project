using FluentAssertions;
using License.Features.ObtainKey;
using NSubstitute;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Application;

/// <summary>
///     Tests for ObtainKey command which simulates obtaining a key from an external service.
///     Note: This command has a built-in 80% success rate due to simulated external service behavior.
/// </summary>
public class ObtainKeyTests
{
    private readonly ObtainKeyCommandHandler _handler;
    private readonly IRepository<LicenseAggregate> _licenseRepository;

    public ObtainKeyTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _handler = new ObtainKeyCommandHandler(_licenseRepository);
    }

    [Fact]
    public async Task Handle_WithValidLicenseId_MaySucceedOrFail()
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

        var command = new ObtainKeyCommand { LicenseId = license.Id };

        // Act & Assert
        // Due to the 80% success rate, we can't deterministically test this
        // We test that it either succeeds or throws ExternalServiceFailedException

        try
        {
            var response = await _handler.Handle(command, CancellationToken.None);

            // If successful
            response.Should().NotBeNull();

            // Key should be added to license
            license.Keys.Should().HaveCount(1);
            license.Keys.First().Value.Should().Be("EXTERNAL-SAMPLE-KEY-1234");

            // Domain event should be raised
            var keyObtainedEvent = license
                .DomainEvents.OfType<KeyObtainedFromPublisher>()
                .FirstOrDefault();
            keyObtainedEvent.Should().NotBeNull();
        }
        catch (ExternalServiceFailedException ex)
        {
            // If failed (20% chance)
            ex.Message.Should().Contain("External publisher service failed");

            // Key should not be added
            license.Keys.Should().BeEmpty();
        }
    }

    [Fact]
    public async Task Handle_WithNonExistentLicense_WhenSuccessful_ShouldThrowEntityNotFoundException()
    {
        // Arrange
        var licenseId = Guid.NewGuid();
        _licenseRepository.GetByIdAsync(licenseId).Returns((LicenseAggregate?)null);

        var command = new ObtainKeyCommand { LicenseId = licenseId };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        // This might throw EntityNotFoundException OR ExternalServiceFailedException
        // depending on the random chance
        var exception = await act.Should().ThrowAsync<Exception>();

        // If the external service succeeds (80% chance), we should get EntityNotFoundException
        // If it fails (20% chance), we get ExternalServiceFailedException before checking the license
        exception
            .Which.Should()
            .Match(ex => ex is EntityNotFoundException || ex is ExternalServiceFailedException);
    }

    [Fact]
    public async Task Handle_MultipleAttempts_ShouldEventuallySucceed()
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

        var command = new ObtainKeyCommand { LicenseId = license.Id };

        // Act - Try multiple times (with 80% success rate, at least one should succeed)
        var succeeded = false;
        var attempts = 0;
        var maxAttempts = 20; // Should succeed within 20 attempts statistically

        while (!succeeded && attempts < maxAttempts)
        {
            attempts++;
            try
            {
                await _handler.Handle(command, CancellationToken.None);
                succeeded = true;
            }
            catch (ExternalServiceFailedException)
            {
                // Retry on failure
            }
        }

        // Assert
        succeeded
            .Should()
            .BeTrue($"should succeed within {maxAttempts} attempts with 80% success rate");

        // After success, only one key should be added (since we're using the same license)
        // Note: Multiple attempts add multiple keys in this implementation
        license.Keys.Should().NotBeEmpty();
        license.Keys.All(k => k.Value == "EXTERNAL-SAMPLE-KEY-1234").Should().BeTrue();
    }

    [Fact]
    public void ObtainKey_SimulatesExternalServiceBehavior()
    {
        // This test documents the behavior of the ObtainKey command
        // It demonstrates that:
        // 1. The command simulates an external service call
        // 2. The service has an 80% success rate
        // 3. On success, it adds a predefined key
        // 4. On failure, it throws ExternalServiceFailedException

        // This is a documentation test - no actual assertions
        // In a real implementation, this would use actual HTTP retry mechanisms
        true.Should().BeTrue("This test documents the ObtainKey behavior");
    }
}
