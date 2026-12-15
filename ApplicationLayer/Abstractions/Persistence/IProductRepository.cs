using DomainLayer.Entities;

namespace ApplicationLayer.Abstractions.Persistence;

/// <summary>
/// Persistence port for the <see cref="Product"/> aggregate.
/// The implementation lives in the infrastructure layer; the application layer only knows
/// this abstraction (dependency inversion).
/// </summary>
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Removes the product when it exists.</summary>
    /// <returns><c>true</c> when a row was deleted, <c>false</c> when the product does not exist.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
