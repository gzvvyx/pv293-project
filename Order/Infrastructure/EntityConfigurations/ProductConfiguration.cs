using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Aggregates;

namespace Order.Infrastructure.EntityConfigurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);

        builder.Property(e => e.Description).IsRequired().HasMaxLength(1000);

        builder.OwnsOne(
            p => p.Price,
            priceBuilder =>
            {
                priceBuilder.Property(p => p.Amount).HasColumnName("Amount").HasPrecision(18, 2);
                priceBuilder.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
            }
        );

        SeedData(builder);
    }

    private static void SeedData(EntityTypeBuilder<Product> builder)
    {
        // nothing to seed for now
    }
}
