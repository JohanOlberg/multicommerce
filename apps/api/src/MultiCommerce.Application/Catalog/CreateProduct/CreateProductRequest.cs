namespace MultiCommerce.Application.Catalog;

public record CreateProductRequest(
    string Name,
    string Description,
    decimal Price
);