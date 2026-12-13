
using Ecommerce_Revision.Data;
using Ecommerce_Revision.DTOs;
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
            .Include(p => p.Inventory)
            .OrderBy(p => p.ProductName)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)>
        SearchAsync(ProductQueryParameters parameters)
    {
        IQueryable<Product> query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Inventory);

        // Keyword search
        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
        {
            string searchTerm = parameters.SearchTerm.Trim();

            query = query.Where(p =>
                p.ProductName.Contains(searchTerm) ||
                (p.Description != null &&
                 p.Description.Contains(searchTerm)));
        }

        // Category filter
        if (parameters.CategoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == parameters.CategoryId.Value);
        }

        // Minimum price
        if (parameters.MinPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price >= parameters.MinPrice.Value);
        }

        // Maximum price
        if (parameters.MaxPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price <= parameters.MaxPrice.Value);
        }

        // Active/inactive filter
        if (parameters.IsActive.HasValue)
        {
            query = query.Where(p =>
                p.IsActive == parameters.IsActive.Value);
        }

        int totalCount = await query.CountAsync();

        bool descending =
            parameters.SortOrder.Equals(
                "desc",
                StringComparison.OrdinalIgnoreCase);

        // Sorting is restricted to supported columns.
        query = parameters.SortBy.ToLowerInvariant() switch
        {
            "price" => descending
                ? query.OrderByDescending(p => p.Price)
                    .ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.Price)
                    .ThenBy(p => p.ProductId),

            "stockquantity" => descending
                ? query.OrderByDescending(p => p.Inventory.QuantityAvailable)
                    .ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.Inventory.QuantityAvailable)
                    .ThenBy(p => p.ProductId),

            _ => descending
                ? query.OrderByDescending(p => p.ProductName)
                    .ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.ProductName)
                    .ThenBy(p => p.ProductId)
        };

        var items = await query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(c =>
                c.CategoryId == categoryId &&
                c.IsActive);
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
