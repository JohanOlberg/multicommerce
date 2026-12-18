namespace MultiCommerce.Domain.Models;

public record UpdateProductData(
    string Name,
    string Description,
    decimal Price
);