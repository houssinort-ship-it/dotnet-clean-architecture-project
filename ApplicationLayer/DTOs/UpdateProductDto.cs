using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs;

/// <summary>
/// Input model for updating a product.
/// The identifier comes from the route, never from the body, so a payload can not
/// silently target another resource.
/// </summary>
public sealed class UpdateProductDto
{
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Product name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0 and at most 1000000.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
    public int Stock { get; set; }
}
