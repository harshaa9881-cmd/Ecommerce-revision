
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services.Interfaces;

namespace Ecommerce_Revision.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await _categoryRepository.GetByIdAsync(id);
    }

    public async Task<Category> CreateCategoryAsync(CategoryCreateDto dto)
    {
        string categoryName = dto.CategoryName.Trim();

        if (string.IsNullOrWhiteSpace(categoryName))
            throw new ArgumentException("Category name is required.");

        var existingCategory =
            await _categoryRepository.GetByNameAsync(categoryName);

        if (existingCategory != null)
            throw new InvalidOperationException("Category name already exists.");

        var category = new Category
        {
            CategoryName = categoryName,
            Description = dto.Description?.Trim(),
            IsActive = true
        };

        await _categoryRepository.AddAsync(category);

        return category;
    }

    public async Task<bool> UpdateCategoryAsync(int id, CategoryUpdateDto dto)
    {
        if (id <= 0)
            return false;

        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return false;

        string categoryName = dto.CategoryName.Trim();

        if (string.IsNullOrWhiteSpace(categoryName))
            throw new ArgumentException("Category name is required.");

        var existingCategory =
            await _categoryRepository.GetByNameAsync(categoryName);

        if (existingCategory != null &&
            existingCategory.CategoryId != id)
        {
            throw new InvalidOperationException("Category name already exists.");
        }

        category.CategoryName = categoryName;
        category.Description = dto.Description?.Trim();
        category.IsActive = dto.IsActive;

        await _categoryRepository.UpdateAsync(category);

        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        if (id <= 0)
            return false;

        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return false;

        bool hasProducts =
            await _categoryRepository.HasProductsAsync(id);

        if (hasProducts)
        {
            throw new InvalidOperationException(
                "Cannot delete a category that contains products. Deactivate it instead.");
        }

        await _categoryRepository.DeleteAsync(category);

        return true;
    }
}
