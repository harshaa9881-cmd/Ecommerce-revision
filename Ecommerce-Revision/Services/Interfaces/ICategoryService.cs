
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;

namespace Ecommerce_Revision.Services.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllCategoriesAsync();

    Task<Category?> GetCategoryByIdAsync(int id);

    Task<Category> CreateCategoryAsync(CategoryCreateDto dto);

    Task<bool> UpdateCategoryAsync(int id, CategoryUpdateDto dto);

    Task<bool> DeleteCategoryAsync(int id);
}
