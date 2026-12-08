using Ecommerce_Revision.Models;

namespace Ecommerce_Revision.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();

        Task<Category?> GetByIdAsync(int id);
    }
}