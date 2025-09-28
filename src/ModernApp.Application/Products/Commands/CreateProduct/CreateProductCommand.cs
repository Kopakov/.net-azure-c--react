using MediatR;
using ModernApp.Application.DTOs;

namespace ModernApp.Application.Products.Commands.CreateProduct;

public record CreateProductCommand : IRequest<ProductDto>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string SKU { get; init; } = string.Empty;
    public int StockQuantity { get; init; }
    public string? ImageUrl { get; init; }
    public string Category { get; init; } = string.Empty;
    public bool IsActive { get; init; } = true;
}
