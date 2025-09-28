using MediatR;
using ModernApp.Application.DTOs;

namespace ModernApp.Application.Products.Queries.GetProducts;

public record GetProductsQuery : IRequest<List<ProductDto>>
{
    public string? Category { get; init; }
    public bool? IsActive { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
