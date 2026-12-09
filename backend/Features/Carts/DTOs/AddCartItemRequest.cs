namespace amazon.Features.Carts.DTOs;

public class AddCartItemRequest
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}