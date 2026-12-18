namespace MultiCommerce.Domain.Catalog;

public record UpdateProductData(
    string Name,
    string Description,
    decimal Price
);