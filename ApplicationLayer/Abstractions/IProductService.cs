using ApplicationLayer.DTOs;

namespace ApplicationLayer.Abstractions;

/// <summary>Use cases exposed by the application layer for the product resource.</summary>
public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">When the product does not exist.</exception>
    Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">When the product does not exist.</exception>
    Task UpdateAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">When the product does not exist.</exception>
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
