
using Ecommerce_Revision.Data;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ecommerce_Revision.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        return await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable);
    }

    public async Task<bool> CustomerExistsAsync(int customerId)
    {
        return await _context.Customers.AnyAsync(
            c => c.CustomerId == customerId && c.IsActive);
    }

    public async Task<Cart?> GetCartForCheckoutAsync(int customerId)
    {
        return await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Category)
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Inventory)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);
    }

    public async Task AddAddressAsync(Address address)
    {
        await _context.Addresses.AddAsync(address);
    }

    public async Task AddOrderAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public void ClearCartItems(Cart cart)
    {
        _context.CartItems.RemoveRange(cart.CartItems);
    }

    public async Task<List<Order>> GetOrdersByCustomerAsync(
        int customerId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.ShippingAddress)
            .Include(o => o.Payment)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(
        int customerId,
        int orderId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.ShippingAddress)
            .Include(o => o.Payment)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o =>
                o.OrderId == orderId &&
                o.CustomerId == customerId);
    }

    public async Task<Order?> GetOrderForCancellationAsync(
    int customerId,
    int orderId)
    {
        return await _context.Orders
            .Include(o => o.Payment)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.Inventory)
            .FirstOrDefaultAsync(o =>
                o.OrderId == orderId &&
                o.CustomerId == customerId);
    }
}
