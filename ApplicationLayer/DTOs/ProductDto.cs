namespace ApplicationLayer.DTOs;

/// <summary>Read model returned to API consumers.</summary>
public sealed record ProductDto(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock);
