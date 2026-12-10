
using Ecommerce_Revision.DTOs;

namespace Ecommerce_Revision.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CheckoutAsync(
        int customerId,
        CheckoutRequestDto dto);

    Task<IEnumerable<OrderResponseDto>> GetOrderHistoryAsync(
        int customerId);

    Task<OrderResponseDto?> GetOrderDetailsAsync(
        int customerId,
        int orderId);

    Task<bool> CancelOrderAsync(
        int customerId,
        int orderId);
}

