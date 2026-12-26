using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Entities;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");

            builder.HasKey(item => item.Id);
            builder.Property(item => item.Id)
                .HasConversion(id => id.Value, value => OrderItemId.Of(value))
                .ValueGeneratedNever();

            builder.Property(item => item.OrderId)
                .HasConversion(id => id.Value, value => OrderId.Of(value));

            builder.Property(item => item.Price).HasPrecision(18, 2);
            builder.Property(item => item.Discount).HasPrecision(18, 2);
        }
    }
}
