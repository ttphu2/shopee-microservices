using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Entities;

namespace Ordering.Infrastructure.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(product => new { product.ProductId, product.SkuCode });

            builder.Property(product => product.ProductId).HasMaxLength(64).ValueGeneratedNever();
            builder.Property(product => product.SkuCode).HasMaxLength(64).ValueGeneratedNever();

            // ProductRepository.GetBySkuCodesAsync filters by SKU code only.
            builder.HasIndex(product => product.SkuCode);

            builder.Property(product => product.Name).HasMaxLength(256).IsRequired();

            builder.Property(product => product.Price).HasPrecision(18, 2);
        }
    }
}
