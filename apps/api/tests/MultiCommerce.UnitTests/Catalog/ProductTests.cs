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

    public void Constructor_WithInvalidParams_ShouldThrowArgumentException(
    string name,
    string description,
    decimal price)
    {

        // Act + Assert
        Assert.Throws<ArgumentException>(
            () => new Product(name, description, price)
        );
    }

    [Fact]
    public void UpdateDetails_WithValidData_ShouldUpdateProduct()
    {
        // Arrange
        var product = new Product(
            "Notebook Dell",
            "Notebook Dell Inspiron",
            3500m
        );

        var updateData = new UpdateProductData(
            Name: "Notebook Lenovo",
            Description: "Notebook Lenovo ThinkPad",
            Price: 4500m
        );
        // Act
        product.UpdateDetails(updateData);

        // Assert
        Assert.Equal("Notebook Lenovo", product.Name);
        Assert.Equal("Notebook Lenovo ThinkPad", product.Description);
        Assert.Equal(4500m, product.Price);
        Assert.NotNull(product.UpdatedAt);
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
        var product = new Product(
            "Notebook Dell",
            "Notebook Dell Inspiron",
            3500m
        );
        var updateData = new UpdateProductData(
        name,
        description,
        price
    );

        // Act + Assert
        Assert.Throws<ArgumentException>(
            () => product.UpdateDetails(updateData)
        );
        Assert.Equal("Notebook Dell", product.Name);
        Assert.Equal("Notebook Dell Inspiron", product.Description);
        Assert.Equal(3500m, product.Price);
        Assert.Null(product.UpdatedAt);
    }


}