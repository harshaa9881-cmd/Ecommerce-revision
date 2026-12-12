
using Ecommerce_Revision.Data;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Revision.Repositories;

public class CartRepository : ICartRepository
{
    private readonly ApplicationDbContext _context;

    public CartRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CustomerExistsAsync(int customerId)
    {
        return await _context.Customers
            .AnyAsync(c => c.CustomerId == customerId);
    }

    public async Task<Cart?> GetByCustomerIdAsync(int customerId)
    {
        return await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Inventory)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);
    }

    public async Task<Product?> GetProductByIdAsync(int productId)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task<CartItem?> GetCartItemAsync(
        int cartId,
        int cartItemId)
    {
        return await _context.CartItems
            .Include(ci => ci.Product)
                .ThenInclude(p => p.Inventory)
            .FirstOrDefaultAsync(ci =>
                ci.CartId == cartId &&
                ci.CartItemId == cartItemId);
    }

    public async Task AddCartAsync(Cart cart)
    {
        await _context.Carts.AddAsync(cart);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCartItemAsync(CartItem cartItem)
    {
        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();
    }
}
