using ApplicationLayer.Abstractions;
using ApplicationLayer.Abstractions.Persistence;
using ApplicationLayer.DTOs;
using ApplicationLayer.Exceptions;
using ApplicationLayer.Mapping;
using DomainLayer.Entities;

namespace ApplicationLayer.Services;

/// <summary>
/// Orchestrates the product use cases. Contains no persistence or HTTP concerns:
/// it depends on the <see cref="IProductRepository"/> port only.
/// </summary>
public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);
        return products.ToDtoList();
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await GetProductOrThrowAsync(id, cancellationToken);
        return product.ToDto();
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var product = Product.Create(dto.Name, dto.Description, dto.Price, dto.Stock);

        await _repository.AddAsync(product, cancellationToken);
        return product.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var product = await GetProductOrThrowAsync(id, cancellationToken);
        product.UpdateDetails(dto.Name, dto.Description, dto.Price, dto.Stock);

        await _repository.UpdateAsync(product, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
            throw new NotFoundException(nameof(Product), id);
    }

    private async Task<Product> GetProductOrThrowAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            throw new NotFoundException(nameof(Product), id);
        return product;
    }
}
