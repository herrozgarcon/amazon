using amazon.Features.Carts.Models;

namespace amazon.Features.Carts.repositories.interfaceRepos;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(int userId);

    Task<Cart> CreateAsync(Cart cart);

    Task<CartItem?> GetCartItemAsync(int cartId, int productId);

    Task<CartItem?> GetCartItemByIdAsync(int cartId, int cartItemId);

    Task<CartItem> AddItemAsync(CartItem cartItem);

    Task UpdateItemAsync(CartItem cartItem);

    Task<bool> RemoveItemAsync(CartItem cartItem);
}