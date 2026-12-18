using Xunit;
using MultiCommerce.Domain.Catalog;

namespace MultiCommerce.Domain.Tests.Catalog;

public class ProductTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateProduct()
    {
        // Arrange
        string name = "Notebook Dell";
        string description = "Notebook Dell Inspiron";
        decimal price = 3500m;

        // Act
        var product = new Product(name, description, price);

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal(name, product.Name);
        Assert.Equal(description, product.Description);
        Assert.Equal(price, product.Price);
        Assert.True(product.IsActive);
        Assert.Null(product.UpdatedAt);
        Assert.NotEqual(default, product.CreatedAt);
    }

    [Theory]
    [InlineData("", "", 0)]
    [InlineData("   ", "      ", 0)]
    [InlineData("Dell", "Dell", -1)]
    [InlineData("This product name exceeds the allowed limit of characters.",
    "This product description exceeds the allowed limit of characters.", -0)]
    public void Constructor_WithInvalidName_ShouldThrowArgumentException(
    string name,
    string description,
    decimal price)
    {

        // Act + Assert
        Assert.Throws<ArgumentException>(
            () => new Product(name, description, price)
        );
    }

    [Theory]
    //name invalid
    [InlineData("", "This product descriptio is good", 1)]
    [InlineData("   ", "This product descriptio is good", 1)]
    [InlineData("Dell", "This product descriptio is good", 1)]
    [InlineData("This product name exceeds the allowed limit of characters.",
    "This product descriptio is good", 1)]
    //description invalid
    [InlineData("This product name is good", "", 1)]
    [InlineData("This product name is good", "       ", 1)]
    [InlineData("This product name is good", "Desc...", 1)]
    [InlineData("This product name is good",
    "This product descriptio exceeds the allowed limit of characters even value is more then 100", 1)]
    //price invalid
    [InlineData("This product name is good", "his product descriptio is good", -10)]

    public void Update_WithInvalidParams_ShouldThrowArgumentException(
    string name,
    string description,
    decimal price)
    {

        // Act + Assert
        Assert.Throws<ArgumentException>(
            () => new Product(name, description, price)
        );
    }

}