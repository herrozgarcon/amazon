using amazon.Features.Users.Models;

namespace amazon.Features.Carts.Models;

public class Cart
{
    public int CartId { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Users.Models.Users User { get; set; } = null!;

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}