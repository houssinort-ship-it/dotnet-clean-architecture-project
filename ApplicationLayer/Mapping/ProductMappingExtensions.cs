using ApplicationLayer.DTOs;
using DomainLayer.Entities;

namespace ApplicationLayer.Mapping;

/// <summary>Explicit, allocation-light mapping between the domain entity and its DTOs.</summary>
public static class ProductMappingExtensions
{
    public static ProductDto ToDto(this Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.Stock);

    public static IReadOnlyList<ProductDto> ToDtoList(this IEnumerable<Product> products)
        => products.Select(ToDto).ToList();
}
