using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace License.Infrastructure.EntityConfigurations;

public class LicenseConfiguration : IEntityTypeConfiguration<Domain.Aggregates.License>
{
    public void Configure(EntityTypeBuilder<Domain.Aggregates.License> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(e => e.ValidFrom)
            .IsRequired();
        builder.Property(e => e.ValidTo)
            .IsRequired();
        builder.OwnsMany(e => e.Keys, keysBuilder =>
        {
            keysBuilder.ToTable("Keys");
            keysBuilder.WithOwner().HasForeignKey("LicenseId");
            keysBuilder.HasKey("Id");
            keysBuilder.Property(k => k.Id).ValueGeneratedNever();
            keysBuilder.Property(k => k.Value)
                .IsRequired()
                .HasMaxLength(100);
        });

        // todo: add other properties

        // builder
        //     .HasOne(e => e.Owner)
        //     .WithMany(o => o.Licenses)
        //     .HasForeignKey(e => e.OwnerId)
        //     .IsRequired(false)
        //     .OnDelete(DeleteBehavior.Restrict);

        SeedData(builder);
    }

    private static void SeedData(EntityTypeBuilder<Domain.Aggregates.License> builder)
    {
        // Using anonymous types for seeding entities with private setters
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            // TODO: add seed data for License entity
        );
    }
}
