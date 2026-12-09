namespace amazon.Features.Carts.DTOs;

public class CartResponse
{
    public int CartId { get; set; }

    public int UserId { get; set; }

    public List<CartItemResponse> Items { get; set; } = new();

    public decimal TotalAmount { get; set; }
}