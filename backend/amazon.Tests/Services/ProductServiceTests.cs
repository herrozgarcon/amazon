using amazon.Features.Categories.Models;
using Moq;
using Xunit;

using amazon.Features.Products.Services;
using amazon.Features.Products.repositories.interfaceRepos;
using amazon.Features.Categories.repositories.interfaceRepos;
using amazon.Features.Products.Models;
using amazon.Features.Products.DTOs;

namespace amazon.Tests.Services;

public class ProductServiceTests
{
    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsProductResponse()
    {
        // Arrange

        var product = new Product
        {
            ProductId = 1,
            CategoryId = 2,
            Name = "Wireless Mouse",
            Description = "Bluetooth mouse",
            Price = 799,
            StockQuantity = 10,
            ImageUrl = "mouse.jpg"
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(product);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act

        var result = await productService.GetByIdAsync(1);

        // Assert

        Assert.NotNull(result);
        Assert.Equal(1, result.ProductId);
        Assert.Equal(2, result.CategoryId);
        Assert.Equal("Wireless Mouse", result.Name);
        Assert.Equal(799, result.Price);
        Assert.Equal(10, result.StockQuantity);

        productRepositoryMock.Verify(
            repo => repo.GetByIdAsync(1),
            Times.Once
        );
    }
    
    
    [Fact]
    public async Task GetByIdAsync_WhenProductDoesNotExist_ReturnsNull()
    {
        // Arrange
        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetByIdAsync(100))
            .ReturnsAsync((Product?)null);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.GetByIdAsync(100);

        // Assert
        Assert.Null(result);

        productRepositoryMock.Verify(
            repo => repo.GetByIdAsync(100),
            Times.Once
        );
    }
    
    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product
            {
                ProductId = 1,
                CategoryId = 2,
                Name = "Wireless Mouse",
                Price = 799,
                StockQuantity = 10
            },
            new Product
            {
                ProductId = 2,
                CategoryId = 3,
                Name = "Mechanical Keyboard",
                Price = 2499,
                StockQuantity = 5
            },
            new Product
            {
                ProductId = 3,
                CategoryId = 2,
                Name = "USB Cable",
                Price = 199,
                StockQuantity = 20
            }
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(products);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);

        Assert.Equal("Wireless Mouse", result[0].Name);
        Assert.Equal("Mechanical Keyboard", result[1].Name);
        Assert.Equal("USB Cable", result[2].Name);

        productRepositoryMock.Verify(
            repo => repo.GetAllAsync(),
            Times.Once
        );
    }
    
    [Fact]
    public async Task CreateAsync_WhenValidRequest_CreatesProduct()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            CategoryId = 2,
            Name = "  Wireless Mouse  ",
            Description = "Bluetooth mouse",
            Price = 799,
            StockQuantity = 10,
            ImageUrl = "mouse.jpg"
        };

        var category = new Category
        {
            CategoryId = 2
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(category);

        productRepositoryMock
            .Setup(repo => repo.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product product) =>
            {
                product.ProductId = 1;
                return product;
            });

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.CreateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ProductId);
        Assert.Equal(2, result.CategoryId);
        Assert.Equal("Wireless Mouse", result.Name);
        Assert.Equal(799, result.Price);
        Assert.Equal(10, result.StockQuantity);

        categoryRepositoryMock.Verify(
            repo => repo.GetByIdAsync(2),
            Times.Once
        );

        productRepositoryMock.Verify(
            repo => repo.CreateAsync(It.Is<Product>(
                p => p.Name == "Wireless Mouse" &&
                     p.CategoryId == 2 &&
                     p.Price == 799
            )),
            Times.Once
        );
    }
    
    [Fact]
    public async Task CreateAsync_WhenCategoryDoesNotExist_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            CategoryId = 100,
            Name = "Wireless Mouse",
            Description = "Bluetooth mouse",
            Price = 799,
            StockQuantity = 10,
            ImageUrl = "mouse.jpg"
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(100))
            .ReturnsAsync((Category?)null);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.CreateAsync(request)
        );

        Assert.Equal(
            "The selected category does not exist.",
            exception.Message
        );

        // Verify that the product was never saved
        productRepositoryMock.Verify(
            repo => repo.CreateAsync(It.IsAny<Product>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task CreateAsync_WhenProductNameIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            CategoryId = 2,
            Name = " ",
            Price = 799,
            StockQuantity = 10
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2 });

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.CreateAsync(request)
        );

        Assert.Equal("Product name is required.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.CreateAsync(It.IsAny<Product>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task CreateAsync_WhenPriceIsNegative_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            CategoryId = 2,
            Name = "Wireless Mouse",
            Price = -100,
            StockQuantity = 10
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2 });

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.CreateAsync(request)
        );

        Assert.Equal("Price cannot be negative.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.CreateAsync(It.IsAny<Product>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task CreateAsync_WhenStockQuantityIsNegative_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            CategoryId = 2,
            Name = "Wireless Mouse",
            Price = 799,
            StockQuantity = -5
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2 });

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.CreateAsync(request)
        );

        Assert.Equal(
            "Stock quantity cannot be negative.",
            exception.Message
        );

        productRepositoryMock.Verify(
            repo => repo.CreateAsync(It.IsAny<Product>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task CreateAsync_WhenPriceIsZero_CreatesProduct()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            CategoryId = 2,
            Name = "Free Sample",
            Price = 0,
            StockQuantity = 5
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2 });

        productRepositoryMock
            .Setup(repo => repo.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product product) =>
            {
                product.ProductId = 10;
                return product;
            });

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.CreateAsync(request);

        // Assert
        Assert.Equal(10, result.ProductId);
        Assert.Equal(0, result.Price);

        productRepositoryMock.Verify(
            repo => repo.CreateAsync(It.IsAny<Product>()),
            Times.Once
        );
    }
    
    [Fact]
    public async Task CreateAsync_WhenStockQuantityIsZero_CreatesProduct()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            CategoryId = 2,
            Name = "Wireless Mouse",
            Price = 799,
            StockQuantity = 0
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2 });

        productRepositoryMock
            .Setup(repo => repo.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product product) =>
            {
                product.ProductId = 11;
                return product;
            });

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.CreateAsync(request);

        // Assert
        Assert.Equal(11, result.ProductId);
        Assert.Equal(0, result.StockQuantity);

        productRepositoryMock.Verify(
            repo => repo.CreateAsync(It.IsAny<Product>()),
            Times.Once
        );
    }
    
    [Fact]
    public async Task UpdateAsync_WhenProductExists_UpdatesProduct()
    {
        // Arrange
        var existingProduct = new Product
        {
            ProductId = 1,
            CategoryId = 2,
            Name = "Old Mouse",
            Price = 500,
            StockQuantity = 5
        };

        var request = new UpdateProductRequest
        {
            CategoryId = 3,
            Name = "Updated Mouse",
            Description = "New wireless mouse",
            Price = 999,
            StockQuantity = 15,
            ImageUrl = "updated-mouse.jpg"
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(3))
            .ReturnsAsync(new Category { CategoryId = 3 });

        productRepositoryMock
            .Setup(repo => repo.UpdateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product product) => product);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.UpdateAsync(1, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ProductId);
        Assert.Equal(3, result.CategoryId);
        Assert.Equal("Updated Mouse", result.Name);
        Assert.Equal("New wireless mouse", result.Description);
        Assert.Equal(999, result.Price);
        Assert.Equal(15, result.StockQuantity);
        Assert.Equal("updated-mouse.jpg", result.ImageUrl);

        productRepositoryMock.Verify(
            repo => repo.UpdateAsync(It.IsAny<Product>()),
            Times.Once
        );
    }
    
    [Fact]
    public async Task UpdateAsync_WhenProductDoesNotExist_ReturnsNull()
    {
        // Arrange
        var request = new UpdateProductRequest
        {
            CategoryId = 2,
            Name = "Updated Mouse",
            Price = 999,
            StockQuantity = 10
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetByIdAsync(100))
            .ReturnsAsync((Product?)null);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.UpdateAsync(100, request);

        // Assert
        Assert.Null(result);

        categoryRepositoryMock.Verify(
            repo => repo.GetByIdAsync(It.IsAny<int>()),
            Times.Never
        );

        productRepositoryMock.Verify(
            repo => repo.UpdateAsync(It.IsAny<Product>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task UpdateAsync_WhenCategoryDoesNotExist_ThrowsArgumentException()
    {
        // Arrange
        var existingProduct = new Product
        {
            ProductId = 1,
            CategoryId = 2,
            Name = "Old Mouse",
            Price = 500,
            StockQuantity = 5
        };

        var request = new UpdateProductRequest
        {
            CategoryId = 100,
            Name = "Updated Mouse",
            Price = 999,
            StockQuantity = 10
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(100))
            .ReturnsAsync((Category?)null);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.UpdateAsync(1, request)
        );

        Assert.Equal(
            "The selected category does not exist.",
            exception.Message
        );

        productRepositoryMock.Verify(
            repo => repo.UpdateAsync(It.IsAny<Product>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task UpdateAsync_WhenProductNameIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var existingProduct = new Product
        {
            ProductId = 1,
            CategoryId = 2,
            Name = "Old Mouse",
            Price = 500,
            StockQuantity = 5
        };

        var request = new UpdateProductRequest
        {
            CategoryId = 2,
            Name = " ",
            Price = 999,
            StockQuantity = 10
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2 });

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.UpdateAsync(1, request)
        );

        Assert.Equal("Product name is required.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.UpdateAsync(It.IsAny<Product>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task UpdateAsync_WhenPriceIsNegative_ThrowsArgumentException()
    {
        // Arrange
        var existingProduct = new Product
        {
            ProductId = 1,
            CategoryId = 2,
            Name = "Old Mouse",
            Price = 500,
            StockQuantity = 5
        };

        var request = new UpdateProductRequest
        {
            CategoryId = 2,
            Name = "Updated Mouse",
            Price = -100,
            StockQuantity = 10
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2 });

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.UpdateAsync(1, request)
        );

        Assert.Equal("Price cannot be negative.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.UpdateAsync(It.IsAny<Product>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task UpdateAsync_WhenStockQuantityIsNegative_ThrowsArgumentException()
    {
        // Arrange
        var existingProduct = new Product
        {
            ProductId = 1,
            CategoryId = 2,
            Name = "Old Mouse",
            Price = 500,
            StockQuantity = 5
        };

        var request = new UpdateProductRequest
        {
            CategoryId = 2,
            Name = "Updated Mouse",
            Price = 999,
            StockQuantity = -5
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2 });

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.UpdateAsync(1, request)
        );

        Assert.Equal(
            "Stock quantity cannot be negative.",
            exception.Message
        );

        productRepositoryMock.Verify(
            repo => repo.UpdateAsync(It.IsAny<Product>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task UpdateAsync_WhenPriceAndStockAreZero_UpdatesProduct()
    {
        // Arrange
        var existingProduct = new Product
        {
            ProductId = 1,
            CategoryId = 2,
            Name = "Old Product",
            Price = 500,
            StockQuantity = 5
        };

        var request = new UpdateProductRequest
        {
            CategoryId = 2,
            Name = "Free Product",
            Price = 0,
            StockQuantity = 0
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        categoryRepositoryMock
            .Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2 });

        productRepositoryMock
            .Setup(repo => repo.UpdateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product product) => product);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.UpdateAsync(1, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(0, result.Price);
        Assert.Equal(0, result.StockQuantity);
    }
    
    [Fact]
    public async Task DeleteAsync_WhenProductExists_ReturnsTrue()
    {
        // Arrange
        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.DeleteAsync(1))
            .ReturnsAsync(true);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.DeleteAsync(1);

        // Assert
        Assert.True(result);

        productRepositoryMock.Verify(
            repo => repo.DeleteAsync(1),
            Times.Once
        );
    }
    
    [Fact]
    public async Task DeleteAsync_WhenProductDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.DeleteAsync(100))
            .ReturnsAsync(false);

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.DeleteAsync(100);

        // Assert
        Assert.False(result);

        productRepositoryMock.Verify(
            repo => repo.DeleteAsync(100),
            Times.Once
        );
    }
    
    [Fact]
    public async Task GetAllAsync_WhenNoProductsExist_ReturnsEmptyList()
    {
        // Arrange
        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(new List<Product>());

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);

        productRepositoryMock.Verify(
            repo => repo.GetAllAsync(),
            Times.Once
        );
    }
    
    
    
    [Fact]
    public async Task SearchAsync_WhenValidRequest_ReturnsPagedProductResponse()
    {
        // Arrange
        var request = new ProductSearchRequest
        {
            SearchTerm = "Mouse",
            CategoryId = 2,
            MinPrice = 100,
            MaxPrice = 2000,
            SortBy = "price",
            SortOrder = "asc",
            PageNumber = 1,
            PageSize = 10
        };

        var products = new List<Product>
        {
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
            }
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        productRepositoryMock
            .Setup(repo => repo.SearchAsync(request))
            .ReturnsAsync((products, 25));

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act
        var result = await productService.SearchAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Products.Count);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(3, result.TotalPages);
        Assert.False(result.HasPreviousPage);
        Assert.True(result.HasNextPage);

        Assert.Equal("Wireless Mouse", result.Products[0].Name);
        Assert.Equal("Gaming Mouse", result.Products[1].Name);

        productRepositoryMock.Verify(
            repo => repo.SearchAsync(request),
            Times.Once
        );
    }

    [Fact]
    public async Task SearchAsync_WhenPageNumberIsInvalid_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductSearchRequest
        {
            PageNumber = 0,
            PageSize = 10
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.SearchAsync(request)
        );

        Assert.Equal("Page number must be at least 1.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.SearchAsync(It.IsAny<ProductSearchRequest>()),
            Times.Never
        );
    }
    
    
    [Fact]
    public async Task SearchAsync_WhenPageSizeIsInvalid_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductSearchRequest
        {
            PageNumber = 1,
            PageSize = 0
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.SearchAsync(request)
        );

        Assert.Equal("Page size must be between 1 and 100.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.SearchAsync(It.IsAny<ProductSearchRequest>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task SearchAsync_WhenPageSizeExceedsMaximum_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductSearchRequest
        {
            PageNumber = 1,
            PageSize = 101
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.SearchAsync(request)
        );

        Assert.Equal("Page size must be between 1 and 100.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.SearchAsync(It.IsAny<ProductSearchRequest>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task SearchAsync_WhenMinPriceIsNegative_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductSearchRequest
        {
            MinPrice = -100
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.SearchAsync(request)
        );

        Assert.Equal("Price cannot be negative.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.SearchAsync(It.IsAny<ProductSearchRequest>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task SearchAsync_WhenMaxPriceIsNegative_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductSearchRequest
        {
            MaxPrice = -100
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.SearchAsync(request)
        );

        Assert.Equal("Price cannot be negative.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.SearchAsync(It.IsAny<ProductSearchRequest>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task SearchAsync_WhenMinPriceExceedsMaxPrice_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductSearchRequest
        {
            MinPrice = 2000,
            MaxPrice = 1000
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.SearchAsync(request)
        );

        Assert.Equal(
            "Minimum price cannot exceed maximum price.",
            exception.Message
        );

        productRepositoryMock.Verify(
            repo => repo.SearchAsync(It.IsAny<ProductSearchRequest>()),
            Times.Never
        );
    }
    
    [Fact]
    public async Task SearchAsync_WhenSortByIsInvalid_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductSearchRequest
        {
            SortBy = "stock"
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.SearchAsync(request)
        );

        Assert.Equal("Invalid sorting field.", exception.Message);

        productRepositoryMock.Verify(
            repo => repo.SearchAsync(It.IsAny<ProductSearchRequest>()),
            Times.Never
        );
    }
    
    
    [Fact]
    public async Task SearchAsync_WhenSortOrderIsInvalid_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductSearchRequest
        {
            SortOrder = "random"
        };

        var productRepositoryMock = new Mock<IProductRepository>();
        var categoryRepositoryMock = new Mock<ICategoryRepository>();

        var productService = new ProductService(
            productRepositoryMock.Object,
            categoryRepositoryMock.Object
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productService.SearchAsync(request)
        );

        Assert.Equal(
            "Sort order must be either 'asc' or 'desc'.",
            exception.Message
        );

        productRepositoryMock.Verify(
            repo => repo.SearchAsync(It.IsAny<ProductSearchRequest>()),
            Times.Never
        );
    }
    
    
}