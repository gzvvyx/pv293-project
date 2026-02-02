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
        builder.HasData(
            new
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Basic Software License",
                Description = "A basic software license for individual users with standard features and 1-year validity.",
                Amount = 49.99m,
                Currency = "EUR",
            },
            new
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Professional Software License",
                Description = "A professional software license with advanced features, priority support, and 2-year validity.",
                Amount = 149.99m,
                Currency = "EUR",
            },
            new
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Enterprise Software License",
                Description = "An enterprise software license with unlimited users, dedicated support, and 3-year validity.",
                Amount = 499.99m,
                Currency = "EUR",
            },
            new
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "Developer Tools License",
                Description = "A comprehensive developer tools license with IDE, debugging tools, and code analysis features.",
                Amount = 99.99m,
                Currency = "EUR",
            },
            new
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                Name = "Cloud Services Package",
                Description = "A cloud services package with 100GB storage, API access, and automated backups for 1 year.",
                Amount = 29.99m,
                Currency = "EUR",
            }
        );
    }
}
