
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;

namespace Ecommerce_Revision.Repositories.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<(IReadOnlyList<Product> Items, int TotalCount)>
        SearchAsync(ProductQueryParameters parameters);

    Task<bool> CategoryExistsAsync(int categoryId);

    Task AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task<bool> HasRelatedRecordsAsync(int productId);

    Task DeleteAsync(Product product);
}
