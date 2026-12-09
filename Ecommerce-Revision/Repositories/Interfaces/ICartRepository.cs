
using Ecommerce_Revision.Models;

namespace Ecommerce_Revision.Repositories.Interfaces;

public interface ICartRepository
{
    Task<bool> CustomerExistsAsync(int customerId);

    Task<Cart?> GetByCustomerIdAsync(int customerId);

    Task<Product?> GetProductByIdAsync(int productId);

    Task<CartItem?> GetCartItemAsync(int cartId, int cartItemId);

    Task AddCartAsync(Cart cart);

    Task SaveChangesAsync();

    Task DeleteCartItemAsync(CartItem cartItem);
}
