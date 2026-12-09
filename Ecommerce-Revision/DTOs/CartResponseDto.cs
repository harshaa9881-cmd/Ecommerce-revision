
namespace Ecommerce_Revision.DTOs;

public class CartResponseDto
{
    public int? CartId { get; set; }

    public int CustomerId { get; set; }

    public List<CartItemResponseDto> Items { get; set; } = [];

    public int TotalQuantity { get; set; }

    public decimal TotalAmount { get; set; }
}
