using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Aggregates;

namespace Order.Infrastructure.EntityConfigurations;

public class OrderConfiguration : IEntityTypeConfiguration<OrderAggregate>
{
    public void Configure(EntityTypeBuilder<OrderAggregate> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.CustomerId);
        builder.Property(e => e.PaymentType).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Status).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.OwnsMany(
            o => o.Items,
            itemBuilder =>
            {
                itemBuilder.WithOwner().HasForeignKey("OrderId");
                itemBuilder.Property<Guid>("Id");
                itemBuilder.HasKey("Id");

                itemBuilder.Property(i => i.ProductId).IsRequired();
                itemBuilder.Property(i => i.ProductName).IsRequired().HasMaxLength(200);
                itemBuilder.Property(i => i.Quantity).IsRequired();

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

                itemBuilder.ToTable("OrderItems");
            }
        );

        builder.ToTable("Orders");
    }
}
