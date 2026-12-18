using MultiCommerce.Domain.Models;

namespace MultiCommerce.Domain.Catalog;

public class Product
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public Product(
       string name,
       string description,
       decimal price
       )
    {
        Name = ValidateString(name, 10, 50);
        Description = ValidateString(description, 10, 50);
        Price = ValidatePrice(price);
        CreatedAt = DateTimeOffset.UtcNow;
        IsActive = true;
    }

    private static decimal ValidatePrice(decimal value)
    {
        if (value < 0)
            throw new ArgumentException("Value cannot be negative.");

        return value;

    }


    public void UpdateDetails(UpdateProductData data)
    {
        string name = ValidateString(data.Name, 10, 50);
        string description = ValidateString(data.Description, 10, 50);
        decimal price = ValidatePrice(data.Price);

        Name = name;
        Description = description;
        Price = price;

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
    private static string ValidateString(
    string value,
    int minLength,
    int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value cannot be empty.");

        value = value.Trim();

        if (value.Length < minLength)
            throw new ArgumentException($"Minimum length is {minLength}.");

        if (value.Length > maxLength)
            throw new ArgumentException($"Maximum length is {maxLength}.");

        return value;
    }

}