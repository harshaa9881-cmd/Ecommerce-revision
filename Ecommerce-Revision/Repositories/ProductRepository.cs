
using Ecommerce_Revision.Data;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Revision.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.ProductName)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(c => c.CategoryId == categoryId && c.IsActive);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasRelatedRecordsAsync(int productId)
    {
        bool existsInCart = await _context.CartItems
            .AnyAsync(ci => ci.ProductId == productId);

        bool existsInOrders = await _context.OrderItems
            .AnyAsync(oi => oi.ProductId == productId);

        return existsInCart || existsInOrders;
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}
