namespace MultiCommerce.Application.Catalog;

public record CreateProductResponse(
    string Name,
    string Description,
    decimal Price,
    Guid Id, 
    bool IsActive,
    DateTimeOffset CreatedAt
);
