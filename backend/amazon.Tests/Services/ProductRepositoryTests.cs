using amazon.Data;
using amazon.Features.Categories.Models;
using amazon.Features.Products.DTOs;
using amazon.Features.Products.Models;
using amazon.Features.Products.repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace amazon.Tests.Repositories;

public class ProductRepositoryTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task SeedProductsAsync(AppDbContext context)
    {
        context.Categories.AddRange(
            new Category
            {
                CategoryId = 1,
                Name = "Electronics",
                Description = "Electronic products"
            },
            new Category
            {
                CategoryId = 2,
                Name = "Accessories",
                Description = "Computer accessories"
            }
        );

        await context.SaveChangesAsync();

        context.Products.AddRange(
            new Product
            {
                ProductId = 1,
                CategoryId = 2,
                Name = "Wireless Mouse",
                Description = "Bluetooth mouse",
                Price = 799,
                StockQuantity = 10,
                ImageUrl = "mouse.jpg"
            },
            new Product
            {
                ProductId = 2,
                CategoryId = 2,
                Name = "Gaming Mouse",
                Description = "Gaming mouse",
                Price = 1499,
                StockQuantity = 5,
                ImageUrl = "gaming-mouse.jpg"
            },
            new Product
            {
                ProductId = 3,
                CategoryId = 1,
                Name = "Keyboard",
                Description = "Mechanical keyboard",
                Price = 1999,
                StockQuantity = 8,
                ImageUrl = "keyboard.jpg"
            },
            new Product
            {
                ProductId = 4,
                CategoryId = 1,
                Name = "Monitor",
                Description = "24 inch display",
                Price = 8999,
                StockQuantity = 4,
                ImageUrl = "monitor.jpg"
            },
            new Product
            {
                ProductId = 5,
                CategoryId = 2,
                Name = "Mouse Pad",
                Description = "Large mouse pad",
                Price = 299,
                StockQuantity = 20,
                ImageUrl = "mousepad.jpg"
            }
        );

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task SearchAsync_WhenSearchingByName_ReturnsMatchingProducts()
    {
        // Arrange
        using var context = CreateContext();
        await SeedProductsAsync(context);

        var repository = new ProductRepository(context);

        var request = new ProductSearchRequest
        {
            SearchTerm = "Mouse"
        };

        // Act
        var (products, totalCount) = await repository.SearchAsync(request);

        // Assert
        Assert.Equal(3, totalCount);
        Assert.Equal(3, products.Count);
        Assert.All(products, product =>
            Assert.Contains("Mouse", product.Name));
    }

    [Fact]
    public async Task SearchAsync_WhenSearchingByDescription_ReturnsMatchingProducts()
    {
        // Arrange
        using var context = CreateContext();
        await SeedProductsAsync(context);

        var repository = new ProductRepository(context);

        var request = new ProductSearchRequest
        {
            SearchTerm = "Mechanical"
        };

        // Act
        var (products, totalCount) = await repository.SearchAsync(request);

        // Assert
        Assert.Equal(1, totalCount);
        Assert.Single(products);
        Assert.Equal("Keyboard", products[0].Name);
    }

    [Fact]
    public async Task SearchAsync_WhenFilteringByCategory_ReturnsCategoryProducts()
    {
        // Arrange
        using var context = CreateContext();
        await SeedProductsAsync(context);

        var repository = new ProductRepository(context);

        var request = new ProductSearchRequest
        {
            CategoryId = 2
        };

        // Act
        var (products, totalCount) = await repository.SearchAsync(request);

        // Assert
        Assert.Equal(3, totalCount);
        Assert.All(products, product =>
            Assert.Equal(2, product.CategoryId));
    }

    [Fact]
    public async Task SearchAsync_WhenFilteringByPriceRange_ReturnsMatchingProducts()
    {
        // Arrange
        using var context = CreateContext();
        await SeedProductsAsync(context);

        var repository = new ProductRepository(context);

        var request = new ProductSearchRequest
        {
            MinPrice = 500,
            MaxPrice = 2000
        };

        // Act
        var (products, totalCount) = await repository.SearchAsync(request);

        // Assert
        Assert.Equal(3, totalCount);
        Assert.All(products, product =>
        {
            Assert.True(product.Price >= 500);
            Assert.True(product.Price <= 2000);
        });
    }

    [Fact]
    public async Task SearchAsync_WhenSortingByPriceDescending_ReturnsProductsInDescendingOrder()
    {
        // Arrange
        using var context = CreateContext();
        await SeedProductsAsync(context);

        var repository = new ProductRepository(context);

        var request = new ProductSearchRequest
        {
            SortBy = "price",
            SortOrder = "desc"
        };

        // Act
        var (products, totalCount) = await repository.SearchAsync(request);

        // Assert
        Assert.Equal(5, totalCount);
        Assert.Equal(
            new decimal[] { 8999, 1999, 1499, 799, 299 },
            products.Select(p => p.Price).ToArray()
        );
    }

    [Fact]
    public async Task SearchAsync_WhenSortingByNameAscending_ReturnsProductsInAscendingOrder()
    {
        // Arrange
        using var context = CreateContext();
        await SeedProductsAsync(context);

        var repository = new ProductRepository(context);

        var request = new ProductSearchRequest
        {
            SortBy = "name",
            SortOrder = "asc"
        };

        // Act
        var (products, totalCount) = await repository.SearchAsync(request);

        // Assert
        Assert.Equal(5, totalCount);
        Assert.Equal(
            new[]
            {
                "Gaming Mouse",
                "Keyboard",
                "Monitor",
                "Mouse Pad",
                "Wireless Mouse"
            },
            products.Select(p => p.Name).ToArray()
        );
    }

    [Fact]
    public async Task SearchAsync_WhenRequestingSecondPage_ReturnsCorrectProducts()
    {
        // Arrange
        using var context = CreateContext();
        await SeedProductsAsync(context);

        var repository = new ProductRepository(context);

        var request = new ProductSearchRequest
        {
            SortBy = "name",
            SortOrder = "asc",
            PageNumber = 2,
            PageSize = 2
        };

        // Act
        var (products, totalCount) = await repository.SearchAsync(request);

        // Assert
        Assert.Equal(5, totalCount);
        Assert.Equal(2, products.Count);
        Assert.Equal("Monitor", products[0].Name);
        Assert.Equal("Mouse Pad", products[1].Name);
    }

    [Fact]
    public async Task SearchAsync_WhenNoProductsMatch_ReturnsEmptyList()
    {
        // Arrange
        using var context = CreateContext();
        await SeedProductsAsync(context);

        var repository = new ProductRepository(context);

        var request = new ProductSearchRequest
        {
            SearchTerm = "NonExistingProduct"
        };

        // Act
        var (products, totalCount) = await repository.SearchAsync(request);

        // Assert
        Assert.Empty(products);
        Assert.Equal(0, totalCount);
    }
}