using Domain.Aggregates.License;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.EntityConfigurations;

public class LicenseConfiguration : IEntityTypeConfiguration<License>
{
    public void Configure(EntityTypeBuilder<License> builder)
    {
        builder.HasKey(e => e.Id);
        // todo: add other properties
        SeedData(builder);
    }

    private static void SeedData(EntityTypeBuilder<License> builder)
    {
        // Using anonymous types for seeding entities with private setters
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            // TODO: add seed data for License entity
        );
    }
}
