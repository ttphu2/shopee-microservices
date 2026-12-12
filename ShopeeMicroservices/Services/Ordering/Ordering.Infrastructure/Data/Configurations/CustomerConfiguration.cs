using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Entities;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(customer => customer.Id);
            builder.Property(customer => customer.Id)
                .HasConversion(id => id.Value, value => CustomerId.Of(value))
                .ValueGeneratedNever();

            builder.Property(customer => customer.Name).HasMaxLength(256).IsRequired();

            builder.Property(customer => customer.Email).HasMaxLength(256).IsRequired();
            builder.HasIndex(customer => customer.Email).IsUnique();
        }
    }
}
