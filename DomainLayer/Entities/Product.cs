using DomainLayer.Exceptions;

namespace DomainLayer.Entities;

/// <summary>
/// Product aggregate root.
/// All instances are created through <see cref="Create"/> or <see cref="Rehydrate"/> so an
/// invalid product can never exist in memory; the invariants live in this single place instead
/// of being duplicated in services or controllers.
/// </summary>
public class Product
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 500;
    public const decimal MaxPrice = 1_000_000m;

    /// <summary>Required by EF Core materialization.</summary>
    private Product()
    {
    }

    private Product(string name, string? description, decimal price, int stock)
    {
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public decimal Price { get; private set; }

    public int Stock { get; private set; }

    /// <summary>Creates a brand new product and enforces every domain invariant.</summary>
    public static Product Create(string name, string? description, decimal price, int stock)
    {
        EnsureValid(name, price, stock);
        return new Product(name.Trim(), Normalize(description), price, stock);
    }

    /// <summary>
    /// Rebuilds an already persisted product (database reads, seed data, tests).
    /// Used where the identity is known in advance.
    /// </summary>
    public static Product Rehydrate(int id, string name, string? description, decimal price, int stock)
        => new(name, description, price, stock) { Id = id };

    /// <summary>Applies new values to the product, re-validating the invariants.</summary>
    public void UpdateDetails(string name, string? description, decimal price, int stock)
    {
        EnsureValid(name, price, stock);
        Name = name.Trim();
        Description = Normalize(description);
        Price = price;
        Stock = stock;
    }

    private static void EnsureValid(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name is required.");

        if (name.Trim().Length > MaxNameLength)
            throw new DomainException($"Product name cannot exceed {MaxNameLength} characters.");

        if (price <= 0 || price > MaxPrice)
            throw new DomainException($"Product price must be greater than 0 and at most {MaxPrice}.");

        if (stock < 0)
            throw new DomainException("Product stock cannot be negative.");
    }

    private static string? Normalize(string? description)
        => string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
