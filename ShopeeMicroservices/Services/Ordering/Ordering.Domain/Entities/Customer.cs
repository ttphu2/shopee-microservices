using Ordering.Domain.Abstractions;
using Ordering.Domain.ValueObjects;

namespace Ordering.Domain.Entities;

public class Customer : Aggregate<CustomerId>
{
    public string Name { get; private set; } = default!;

    public string Email { get; private set; } = default!;

    private Customer()
    {
    }

    public static Customer Create(CustomerId id, string name, string email)
    {
        if (id.Value == Guid.Empty)
        {
            throw new ArgumentException("A customer id is required.", nameof(id));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        return new Customer
        {
            Id = id,
            Name = name,
            Email = email
        };
    }
}
