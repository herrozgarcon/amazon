
using amazon.Features.Carts.DTOs;
using amazon.Features.Carts.Models;
using amazon.Features.Carts.repositories.interfaceRepos;
using amazon.Features.Carts.Services;
using amazon.Features.Products.Models;
using amazon.Features.Products.repositories.interfaceRepos;
using Moq;

namespace amazon.Tests.Services;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> _cartRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly CartService _cartService;

    public CartServiceTests()
    {
        _cartRepositoryMock = new Mock<ICartRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();

        _cartService = new CartService(
            _cartRepositoryMock.Object,
            _productRepositoryMock.Object
        );
    }

    private static Product CreateProduct(
        int productId = 1,
        string name = "Laptop",
        decimal price = 50000,
        int stockQuantity = 10)
    {
        return new Product
        {
            ProductId = productId,
            Name = name,
            Price = price,
            StockQuantity = stockQuantity,
            ImageUrl = "laptop.jpg"
        };
    }

    private static Cart CreateCart(int userId = 1)
    {
        return new Cart
        {
            CartId = 1,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            CartItems = new List<CartItem>()
        };
    }

    // 1. Get existing cart
    [Fact]
    public async Task GetCartAsync_ShouldReturnExistingCart()
    {
        var product = CreateProduct();

        var cart = CreateCart();
        cart.CartItems.Add(new CartItem
        {
            CartItemId = 1,
            CartId = cart.CartId,
            ProductId = product.ProductId,
            Quantity = 2,
            Product = product
        });

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        var result = await _cartService.GetCartAsync(1);

        Assert.Equal(1, result.CartId);
        Assert.Equal(1, result.UserId);
        Assert.Single(result.Items);
        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(100000, result.TotalAmount);
    }

    // 2. Create cart when user has no cart
    [Fact]
    public async Task GetCartAsync_ShouldCreateCart_WhenCartDoesNotExist()
    {
        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync((Cart?)null);

        _cartRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Cart>()))
            .Returns((Cart cart) => Task.FromResult(cart));

        var result = await _cartService.GetCartAsync(1);

        Assert.Equal(1, result.UserId);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalAmount);

        _cartRepositoryMock.Verify(
            r => r.CreateAsync(It.IsAny<Cart>()),
            Times.Once
        );
    }

    // 3. Add a new product to cart
    [Fact]
    public async Task AddItemAsync_ShouldAddNewProduct()
    {
        var product = CreateProduct();
        var cart = CreateCart();

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemAsync(cart.CartId, 1))
            .ReturnsAsync((CartItem?)null);

        _cartRepositoryMock
            .Setup(r => r.AddItemAsync(It.IsAny<CartItem>()))
            .Returns((CartItem item) =>
            {
                item.Product = product;
                cart.CartItems.Add(item);
                return Task.FromResult(item);
            });

        var result = await _cartService.AddItemAsync(
            1,
            new AddCartItemRequest
            {
                ProductId = 1,
                Quantity = 2
            }
        );

        Assert.Single(result.Items);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(100000, result.TotalAmount);

        _cartRepositoryMock.Verify(
            r => r.AddItemAsync(It.IsAny<CartItem>()),
            Times.Once
        );
    }

    // 4. Increase quantity when product already exists
    [Fact]
    public async Task AddItemAsync_ShouldIncreaseQuantity_WhenProductAlreadyExists()
    {
        var product = CreateProduct();
        var cart = CreateCart();

        var existingItem = new CartItem
        {
            CartItemId = 1,
            CartId = cart.CartId,
            ProductId = 1,
            Quantity = 2,
            Product = product
        };

        cart.CartItems.Add(existingItem);

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemAsync(cart.CartId, 1))
            .ReturnsAsync(existingItem);

        _cartRepositoryMock
            .Setup(r => r.UpdateItemAsync(existingItem))
            .Returns(Task.CompletedTask);

        var result = await _cartService.AddItemAsync(
            1,
            new AddCartItemRequest
            {
                ProductId = 1,
                Quantity = 3
            }
        );

        Assert.Single(result.Items);
        Assert.Equal(5, result.Items[0].Quantity);
        Assert.Equal(250000, result.TotalAmount);

        _cartRepositoryMock.Verify(
            r => r.UpdateItemAsync(existingItem),
            Times.Once
        );
    }

    // 5. Reject zero or negative quantity
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task AddItemAsync_ShouldThrowException_WhenQuantityIsInvalid(
        int quantity)
    {
        var request = new AddCartItemRequest
        {
            ProductId = 1,
            Quantity = quantity
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _cartService.AddItemAsync(1, request)
        );
    }

    // 6. Reject product that does not exist
    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenProductDoesNotExist()
    {
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var request = new AddCartItemRequest
        {
            ProductId = 99,
            Quantity = 1
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _cartService.AddItemAsync(1, request)
        );
    }

    // 7. Reject quantity greater than available stock
    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenQuantityExceedsStock()
    {
        var product = CreateProduct(stockQuantity: 5);
        var cart = CreateCart();

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemAsync(cart.CartId, 1))
            .ReturnsAsync((CartItem?)null);

        var request = new AddCartItemRequest
        {
            ProductId = 1,
            Quantity = 6
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddItemAsync(1, request)
        );
    }

    // 8. Update cart item quantity
    [Fact]
    public async Task UpdateItemAsync_ShouldUpdateQuantity()
    {
        var product = CreateProduct();
        var cart = CreateCart();

        var cartItem = new CartItem
        {
            CartItemId = 1,
            CartId = cart.CartId,
            ProductId = 1,
            Quantity = 2,
            Product = product
        };

        cart.CartItems.Add(cartItem);

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemByIdAsync(cart.CartId, 1))
            .ReturnsAsync(cartItem);

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _cartRepositoryMock
            .Setup(r => r.UpdateItemAsync(cartItem))
            .Returns(Task.CompletedTask);

        var result = await _cartService.UpdateItemAsync(
            1,
            1,
            new UpdateCartItemRequest { Quantity = 4 }
        );

        Assert.Equal(4, result.Items[0].Quantity);
        Assert.Equal(200000, result.TotalAmount);
    }

    // 9. Reject update when cart item does not exist
    [Fact]
    public async Task UpdateItemAsync_ShouldThrowException_WhenCartItemDoesNotExist()
    {
        var cart = CreateCart();

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemByIdAsync(cart.CartId, 99))
            .ReturnsAsync((CartItem?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _cartService.UpdateItemAsync(
                1,
                99,
                new UpdateCartItemRequest { Quantity = 2 }
            )
        );
    }

    // 10. Remove cart item
    [Fact]
    public async Task RemoveItemAsync_ShouldRemoveCartItem()
    {
        var product = CreateProduct();
        var cart = CreateCart();

        var cartItem = new CartItem
        {
            CartItemId = 1,
            CartId = cart.CartId,
            ProductId = 1,
            Quantity = 2,
            Product = product
        };

        cart.CartItems.Add(cartItem);

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemByIdAsync(cart.CartId, 1))
            .ReturnsAsync(cartItem);

        _cartRepositoryMock
            .Setup(r => r.RemoveItemAsync(cartItem))
            .Returns(() =>
            {
                cart.CartItems.Remove(cartItem);
                return Task.FromResult(true);
            });

        var result = await _cartService.RemoveItemAsync(1, 1);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalAmount);

        _cartRepositoryMock.Verify(
            r => r.RemoveItemAsync(cartItem),
            Times.Once
        );
    }
}
