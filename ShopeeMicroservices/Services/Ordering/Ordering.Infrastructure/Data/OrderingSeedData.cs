using Ordering.Domain.Entities;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Data
{
    // Customer ids are fixed so Ordering.API/http/ordering.http can use them.
    // Products mirror ProductCatalog's CatalogSeedData SKUs (same product ids, SKU codes and prices).
    public static class OrderingSeedData
    {
        public static readonly CustomerId JohnCustomerId = CustomerId.Of(Guid.Parse("019a7e00-0000-7000-8000-000000000a01"));
        public static readonly CustomerId JaneCustomerId = CustomerId.Of(Guid.Parse("019a7e00-0000-7000-8000-000000000a02"));

        private static readonly PhoneSeed[] Phones =
        [
            new("019a7e00-0000-7000-8000-000000000301", "IPHONE-X", "iPhone X",
                [new("Space Gray", "SG"), new("Silver", "SL")], [new("64GB", 799m), new("256GB", 899m)]),
            new("019a7e00-0000-7000-8000-000000000302", "IPHONE-11", "iPhone 11",
                [new("Black", "BK"), new("White", "WH")], [new("64GB", 699m), new("128GB", 749m)]),
            new("019a7e00-0000-7000-8000-000000000303", "IPHONE-12", "iPhone 12",
                [new("Black", "BK"), new("Blue", "BL")], [new("64GB", 799m), new("128GB", 849m)]),
            new("019a7e00-0000-7000-8000-000000000304", "IPHONE-13", "iPhone 13",
                [new("Midnight", "MN"), new("Blue", "BL")], [new("128GB", 799m), new("256GB", 899m)]),
            new("019a7e00-0000-7000-8000-000000000305", "IPHONE-14", "iPhone 14",
                [new("Midnight", "MN"), new("Blue", "BL")], [new("128GB", 899m), new("256GB", 999m)]),
            new("019a7e00-0000-7000-8000-000000000306", "IPHONE-15", "iPhone 15",
                [new("Black", "BK"), new("Blue", "BL")], [new("128GB", 899m), new("256GB", 999m)]),
            new("019a7e00-0000-7000-8000-000000000307", "IPHONE-16", "iPhone 16",
                [new("Black", "BK"), new("Ultramarine", "UB")], [new("128GB", 999m), new("256GB", 1099m)]),
            new("019a7e00-0000-7000-8000-000000000308", "IPHONE-17", "iPhone 17",
                [new("Black", "BK"), new("Titanium Blue", "TB")], [new("256GB", 1099m), new("512GB", 1299m)]),
        ];

        public static List<Customer> CreateCustomers() =>
        [
            Customer.Create(JohnCustomerId, "John Doe", "john.doe@example.com"),
            Customer.Create(JaneCustomerId, "Jane Smith", "jane.smith@example.com"),
        ];

        // e.g. SKU "IPHONE-X-SG-64" named "iPhone X Space Gray 64GB"
        public static List<Product> CreateProducts() =>
            Phones
                .SelectMany(phone => phone.Colors.SelectMany(color => phone.Storages.Select(storage => Product.Create(
                    phone.ProductId,
                    $"{phone.ProductCode}-{color.Code}-{storage.Size.Replace("GB", string.Empty)}",
                    $"{phone.Name} {color.Name} {storage.Size}",
                    storage.Price))))
                .ToList();

        private sealed record PhoneSeed(string ProductId, string ProductCode, string Name, ColorSeed[] Colors, StorageSeed[] Storages);

        private sealed record ColorSeed(string Name, string Code);

        private sealed record StorageSeed(string Size, decimal Price);
    }
}
