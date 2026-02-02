using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace License.Infrastructure.EntityConfigurations;

public class LicenseConfiguration : IEntityTypeConfiguration<Domain.Aggregates.License>
{
    public void Configure(EntityTypeBuilder<Domain.Aggregates.License> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.ValidFrom).IsRequired();
        builder.Property(e => e.ValidTo).IsRequired();
        //builder.Property(e => e.ProductId).IsRequired();
        //builder.Property(e => e.OwnerId);
        //builder.Property(e => e.LicenseType).IsRequired();
        //builder.Property(e => e.LicenseStatus).IsRequired();

        builder.OwnsMany(
            e => e.Keys,
            keysBuilder =>
            {
                keysBuilder.ToTable("Keys");
                keysBuilder.WithOwner().HasForeignKey("LicenseId");
                keysBuilder.HasKey("Id");
                keysBuilder.Property(k => k.Id).ValueGeneratedNever();
                keysBuilder.Property(k => k.Value).IsRequired().HasMaxLength(100);
            }
        );

        SeedData(builder);
    }

    private static void SeedData(EntityTypeBuilder<Domain.Aggregates.License> builder)
    {
        // Using anonymous types for seeding entities with private setters
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData();
    }
}
