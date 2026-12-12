using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Ordering.Infrastructure.Data
{
    // Applies pending EF Core migrations (Migrations folder), creating the database on first run,
    // then seeds customers and products when their table is empty.
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
        {
            await using var scope = services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<OrderingDbContext>();

            await dbContext.Database.MigrateAsync(cancellationToken);

            if (!await dbContext.Customers.AnyAsync(cancellationToken))
            {
                dbContext.Customers.AddRange(OrderingSeedData.CreateCustomers());
            }

            if (!await dbContext.Products.AnyAsync(cancellationToken))
            {
                dbContext.Products.AddRange(OrderingSeedData.CreateProducts());
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
