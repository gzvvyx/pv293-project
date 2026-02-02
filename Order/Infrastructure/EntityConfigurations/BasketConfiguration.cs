using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Aggregates;

namespace Order.Infrastructure.EntityConfigurations;

public class BasketConfiguration : IEntityTypeConfiguration<Basket>
{
    public void Configure(EntityTypeBuilder<Basket> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.CustomerId);

        builder
            .OwnsMany(
                b => b.Items,
                itemBuilder =>
                {
                    itemBuilder.WithOwner().HasForeignKey("BasketId");
                    itemBuilder.Property<Guid>("Id");
                    itemBuilder.HasKey("Id");

                    itemBuilder.Property(i => i.ProductId).IsRequired();
                    itemBuilder.Property(i => i.ProductName).IsRequired().HasMaxLength(200);

                    itemBuilder.OwnsOne(
                        i => i.UnitPrice,
                        priceBuilder =>
                        {
                            priceBuilder
                                .Property(p => p.Amount)
                                .HasColumnName("Amount")
                                .HasPrecision(18, 2);
                            priceBuilder
                                .Property(p => p.Currency)
                                .HasColumnName("Currency")
                                .HasMaxLength(3);
                        }
                    );

                    itemBuilder.Property(i => i.Quantity).IsRequired();
                    itemBuilder.ToTable("BasketItems");
                }
            )
            .Navigation(b => b.Items)
            .AutoInclude();

        builder.ToTable("Basket");
    }
}
