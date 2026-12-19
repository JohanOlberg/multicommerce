namespace MultiCommerce.Application.Catalog;

public record CreateProductResponse(
    Guid Id, 
    string Name,
    string Description,
    decimal Price,    
    bool IsActive,
    DateTimeOffset CreatedAt
);
