
using Ecommerce_Revision.DTOs;

namespace Ecommerce_Revision.Services.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(int customerId);

    Task<CartResponseDto> AddItemAsync(
        int customerId,
        AddCartItemDto dto);

    Task<bool> UpdateItemAsync(
        int customerId,
        int cartItemId,
        UpdateCartItemDto dto);

    Task<bool> RemoveItemAsync(
        int customerId,
        int cartItemId);
}
