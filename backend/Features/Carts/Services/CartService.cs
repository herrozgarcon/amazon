using amazon.Features.Carts.DTOs;
using amazon.Features.Carts.Models;
using amazon.Features.Carts.repositories.interfaceRepos;
using amazon.Features.Carts.Services.interfaceServices;
using amazon.Features.Products.repositories.interfaceRepos;

namespace amazon.Features.Carts.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<CartResponse> GetCartAsync(int userId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        return MapToResponse(cart);
    }

    public async Task<CartResponse> AddItemAsync(
        int userId,
        AddCartItemRequest request)
    {
        if (request.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var product = await _productRepository.GetByIdAsync(request.ProductId);

        if (product == null)
            throw new KeyNotFoundException("Product not found.");

        var cart = await GetOrCreateCartAsync(userId);

        var existingItem = await _cartRepository.GetCartItemAsync(
            cart.CartId,
            request.ProductId);

        var newQuantity = request.Quantity +
            (existingItem?.Quantity ?? 0);

        if (newQuantity > product.StockQuantity)
            throw new InvalidOperationException(
                "Requested quantity exceeds available stock.");

        if (existingItem != null)
        {
            existingItem.Quantity = newQuantity;

            await _cartRepository.UpdateItemAsync(existingItem);
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Quantity = request.Quantity
            };

            await _cartRepository.AddItemAsync(cartItem);
        }

        return await GetCartAsync(userId);
    }

    public async Task<CartResponse> UpdateItemAsync(
        int userId,
        int cartItemId,
        UpdateCartItemRequest request)
    {
        if (request.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var cart = await GetOrCreateCartAsync(userId);

        var cartItem = await _cartRepository.GetCartItemByIdAsync(
            cart.CartId,
            cartItemId);

        if (cartItem == null)
            throw new KeyNotFoundException("Cart item not found.");

        var product = await _productRepository.GetByIdAsync(
            cartItem.ProductId);

        if (product == null)
            throw new KeyNotFoundException("Product not found.");

        if (request.Quantity > product.StockQuantity)
            throw new InvalidOperationException(
                "Requested quantity exceeds available stock.");

        cartItem.Quantity = request.Quantity;

        await _cartRepository.UpdateItemAsync(cartItem);

        return await GetCartAsync(userId);
    }

    public async Task<CartResponse> RemoveItemAsync(
        int userId,
        int cartItemId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        var cartItem = await _cartRepository.GetCartItemByIdAsync(
            cart.CartId,
            cartItemId);

        if (cartItem == null)
            throw new KeyNotFoundException("Cart item not found.");

        await _cartRepository.RemoveItemAsync(cartItem);

        return await GetCartAsync(userId);
    }

    private async Task<Cart> GetOrCreateCartAsync(int userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);

        if (cart != null)
            return cart;

        cart = new Cart
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        return await _cartRepository.CreateAsync(cart);
    }

    private static CartResponse MapToResponse(Cart cart)
    {
        var items = cart.CartItems.Select(item =>
            new CartItemResponse
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                ImageUrl = item.Product.ImageUrl,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity,
                Subtotal = item.Product.Price * item.Quantity
            }).ToList();

        return new CartResponse
        {
            CartId = cart.CartId,
            UserId = cart.UserId,
            Items = items,
            TotalAmount = items.Sum(item => item.Subtotal)
        };
    }
}
