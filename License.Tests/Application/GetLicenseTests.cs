using Ardalis.Specification;
using FluentAssertions;
using License.Dtos;
using License.Features.GetAllLicenses;
using License.Features.GetLicenseById;
using NSubstitute;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;
using LicenseAggregate = License.Domain.Aggregates.License;

namespace License.Tests.Application;

public class GetLicenseByIdTests
{
    private readonly GetLicenseByIdQueryHandler _handler;
    private readonly IRepository<LicenseAggregate> _licenseRepository;

    public GetLicenseByIdTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _handler = new GetLicenseByIdQueryHandler(_licenseRepository);
    }

    [Fact]
    public async Task Handle_WithValidLicenseId_ShouldReturnLicenseDto()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var license = LicenseAggregate.Create(
            ownerId,
            Guid.NewGuid(),
            "Test License",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );

        // Add some keys
        license.GenerateKey();
        license.GenerateKey();

        _licenseRepository.GetByIdAsync(license.Id).Returns(license);

        var query = new GetLicenseByIdQuery(license.Id);

        // Act
        var response = await _handler.Handle(query, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.License.Should().NotBeNull();
        response.License.Id.Should().Be(license.Id);
        response.License.OwnerId.Should().Be(ownerId);
        response.License.Name.Should().Be("Test License");
        response.License.ValidFrom.Should().BeCloseTo(license.ValidFrom, TimeSpan.FromSeconds(1));
        response.License.ValidTo.Should().BeCloseTo(license.ValidTo, TimeSpan.FromSeconds(1));
        response.License.Keys.Should().HaveCount(2);
    }

    [Fact]
    public async Task Handle_WithNonExistentLicense_ShouldThrowEntityNotFoundException()
    {
        // Arrange
        var licenseId = Guid.NewGuid();
        _licenseRepository.GetByIdAsync(licenseId).Returns((LicenseAggregate?)null);

        var query = new GetLicenseByIdQuery(licenseId);

        // Act
        var act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<EntityNotFoundException>()
            .WithMessage($"License with ID '{licenseId}' was not found.");
    }

    [Fact]
    public async Task Handle_WithLicenseWithoutKeys_ShouldReturnEmptyKeysList()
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

        var query = new GetLicenseByIdQuery(license.Id);

        // Act
        var response = await _handler.Handle(query, CancellationToken.None);

        // Assert
        response.License.Keys.Should().BeEmpty();
    }
}

public class GetAllLicensesTests
{
    private readonly GetAllLicensesQueryHandler _handler;
    private readonly IRepository<LicenseAggregate> _licenseRepository;

    public GetAllLicensesTests()
    {
        _licenseRepository = Substitute.For<IRepository<LicenseAggregate>>();
        _handler = new GetAllLicensesQueryHandler(_licenseRepository);
    }

    [Fact]
    public async Task Handle_WithMultipleLicenses_ShouldReturnAllLicenses()
    {
        // Arrange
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
        var license3 = LicenseAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "License 3",
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1)
        );

        // Note: In a real test with database, this would use the specification
        // For unit tests, we need to mock the ListAsync with specification
        var licenses = new List<LicenseDto>
        {
            new(
                license1.Id,
                license1.OwnerId,
                license1.Name,
                license1.ValidFrom,
                license1.ValidTo,
                license1.Keys
            ),
            new(
                license2.Id,
                license2.OwnerId,
                license2.Name,
                license2.ValidFrom,
                license2.ValidTo,
                license2.Keys
            ),
            new(
                license3.Id,
                license3.OwnerId,
                license3.Name,
                license3.ValidFrom,
                license3.ValidTo,
                license3.Keys
            ),
        };

        _licenseRepository
            .ListAsync(
                Arg.Any<ISpecification<LicenseAggregate, LicenseDto>>(),
                Arg.Any<CancellationToken>()
            )
            .Returns(licenses);

        var query = new GetAllLicensesQuery();

        // Act
        var response = await _handler.Handle(query, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.Licenses.Should().HaveCount(3);
        response.Licenses.Should().Contain(l => l.Name == "License 1");
        response.Licenses.Should().Contain(l => l.Name == "License 2");
        response.Licenses.Should().Contain(l => l.Name == "License 3");
    }

    [Fact]
    public async Task Handle_WithNoLicenses_ShouldReturnEmptyList()
    {
        // Arrange
        _licenseRepository
            .ListAsync(
                Arg.Any<ISpecification<LicenseAggregate, LicenseDto>>(),
                Arg.Any<CancellationToken>()
            )
            .Returns(new List<LicenseDto>());

        var query = new GetAllLicensesQuery();

        // Act
        var response = await _handler.Handle(query, CancellationToken.None);

        // Assert
        response.Should().NotBeNull();
        response.Licenses.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldUseSpecificationToQueryLicenses()
    {
        // Arrange
        _licenseRepository
            .ListAsync(
                Arg.Any<ISpecification<LicenseAggregate, LicenseDto>>(),
                Arg.Any<CancellationToken>()
            )
            .Returns(new List<LicenseDto>());

        var query = new GetAllLicensesQuery();

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        await _licenseRepository
            .Received(1)
            .ListAsync(
                Arg.Any<ISpecification<LicenseAggregate, LicenseDto>>(),
                Arg.Any<CancellationToken>()
            );
    }
}
