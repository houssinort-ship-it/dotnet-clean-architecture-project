using ApplicationLayer.Abstractions.Persistence;
using DomainLayer.Entities;

namespace ApplicationLayer.Tests.Fakes;

/// <summary>In-memory implementation of the repository port used to test use cases in isolation.</summary>
internal sealed class FakeProductRepository : IProductRepository
{
    private readonly List<Product> _products = [];
    private int _nextId = 1;

    public IReadOnlyList<Product> Items => _products;

    public FakeProductRepository(params Product[] seed)
    {
        foreach (var product in seed)
            _products.Add(product);
    }

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Product>>(_products.ToList());

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    public Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        // Ids are assigned by the database in production; emulated here through Rehydrate.
        var persisted = Product.Rehydrate(_nextId++, product.Name, product.Description, product.Price, product.Stock);
        _products.Add(persisted);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var index = _products.FindIndex(p => p.Id == product.Id);
        if (index >= 0)
            _products[index] = product;
        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var removed = _products.RemoveAll(p => p.Id == id) > 0;
        return Task.FromResult(removed);
    }

    /// <summary>Creates a tracked product with a known id (simulates an existing row).</summary>
    public static Product Existing(int id, string name = "Laptop", decimal price = 1500m, int stock = 10)
        => Product.Rehydrate(id, name, "Existing product", price, stock);
}
