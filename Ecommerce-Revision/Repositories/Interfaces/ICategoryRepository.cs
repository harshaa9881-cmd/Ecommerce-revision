
using Ecommerce_Revision.Models;

namespace Ecommerce_Revision.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task<Category?> GetByNameAsync(string categoryName);

    Task AddAsync(Category category);

    Task UpdateAsync(Category category);

    Task<bool> HasProductsAsync(int categoryId);

    Task DeleteAsync(Category category);
}
