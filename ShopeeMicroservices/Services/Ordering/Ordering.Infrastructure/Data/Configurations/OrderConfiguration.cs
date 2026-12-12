using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Entities;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(order => order.Id);
            builder.Property(order => order.Id)
                .HasConversion(id => id.Value, value => OrderId.Of(value))
                .ValueGeneratedNever();

            builder.Property(order => order.CustomerId)
                .HasConversion(id => id.Value, value => CustomerId.Of(value));
            builder.HasIndex(order => order.CustomerId);

            builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(32);

            // Value objects are stored as columns of the Orders table (ShippingAddress_FirstName, Payment_CardName, ...).
            builder.ComplexProperty(order => order.ShippingAddress);
            builder.ComplexProperty(order => order.BillingAddress);
            builder.ComplexProperty(order => order.Payment);

            builder.HasMany(order => order.OrderItems)
                .WithOne()
                .HasForeignKey(item => item.OrderId);
        }
    }
}
