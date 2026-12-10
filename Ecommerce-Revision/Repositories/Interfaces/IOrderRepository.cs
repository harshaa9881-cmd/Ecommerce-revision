
using Ecommerce_Revision.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ecommerce_Revision.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<IDbContextTransaction> BeginTransactionAsync();

    Task<bool> CustomerExistsAsync(int customerId);

    Task<Cart?> GetCartForCheckoutAsync(int customerId);

    Task AddAddressAsync(Address address);

    Task AddOrderAsync(Order order);

    Task SaveChangesAsync();

    void ClearCartItems(Cart cart);

    Task<List<Order>> GetOrdersByCustomerAsync(int customerId);

    Task<Order?> GetOrderByIdAsync(int customerId, int orderId);

    Task<Order?> GetOrderForCancellationAsync(
        int customerId,
        int orderId);
}
