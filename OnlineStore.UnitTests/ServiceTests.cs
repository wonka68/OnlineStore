using Moq;
using OnlineStore.Domain.Models;
using OnlineStore.Services.Implementation;
using OnlineStore.Services.Interfaces;

namespace OnlineStore.UnitTests;

public class ServiceTests
{
    private readonly Mock<IProductCatalog> _mockCatalog;
    private readonly StoreService _storeService;
    private readonly Basket _basket;

    public ServiceTests()
    {
        _mockCatalog = new Mock<IProductCatalog>();
        _basket = new Basket
        {
            ShippingCountry = Country.UK,
            Items = new List<BasketItem>()
        }
        ;
        _storeService = new StoreService(_mockCatalog.Object, _basket);
    }

    [Fact]
    public void AddItem_ValidProduct_AddsToBasket()
    {
        // Arrange
        var product = new Product
        {
            Id = "P001",
            Name = "Laptop",
            Price = 1000,
            IsDiscounted = false
        };
        _mockCatalog.Setup(c => c.GetProductById("P001")).Returns(product);

        // Act
        _storeService.AddItem("P001", 2);
        var total = _storeService.GetTotal(includeVAT: false);

        // Assert
        Assert.Equal(2005, total);
    }

    [Fact]
    public void AddItem_DiscountedProduct_IgnoresDiscountCode()
    {
        // Arrange
        var product = new Product
        {
            Id = "P002",
            Name = "Headphones",
            Price = 200,
            IsDiscounted = true
        };
        var discountCode = new DiscountCode
        {
            Code = "SAVE10",
            Percentage = 10
        };
        _mockCatalog.Setup(c => c.GetProductById("P002")).Returns(product);

        // Act
        _storeService.ApplyDiscountCode(discountCode);
        _storeService.AddItem("P002", 1);
        var total = _storeService.GetTotal(includeVAT: false);

        // Assert
        Assert.Equal(205, total); // No discount applied
    }

    [Fact]
    public void AddItem_NonExistentProduct_ThrowsException()
    {
        // Arrange
        _mockCatalog.Setup(c => c.GetProductById("BAD")).Returns((Product)null);

        // Act & Assert
        var ex = Assert.Throws<Exception>(() => _storeService.AddItem("BAD", 1));
        Assert.Equal("Product not found", ex.Message);
    }

    [Fact]
    public void ApplyDiscountCode_ValidCode_AppliesToNonDiscountedItems()
    {
        // Arrange
        var product = new Product
        {
            Id = "P003",
            Name = "Mouse",
            Price = 50,
            IsDiscounted = false
        };
        var discountCode = new DiscountCode
        {
            Code = "SAVE10",
            Percentage = 10
        };
        _mockCatalog.Setup(c => c.GetProductById("P003")).Returns(product);

        // Act
        _storeService.ApplyDiscountCode(discountCode);
        _storeService.AddItem("P003", 2);
        var total = _storeService.GetTotal(includeVAT: false);

        // Assert
        Assert.Equal(95, total); // 100 - 10%
    }

    [Fact]
    public void GetTotal_IncludesVAT_WhenRequested()
    {
        // Arrange
        var product = new Product
        {
            Id = "P004",
            Name = "Keyboard",
            Price = 100,
            IsDiscounted = false
        };
        _mockCatalog.Setup(c => c.GetProductById("P004")).Returns(product);

        // Act
        _storeService.AddItem("P004", 1);
        var total = _storeService.GetTotal(includeVAT: true);

        // Assert
        Assert.Equal(125, total); // 100 + 20% VAT
    }
}