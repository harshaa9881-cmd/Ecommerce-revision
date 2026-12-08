
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services;
using Moq;
using Xunit;

namespace Ecommerce_Revision.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repositoryMock;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _repositoryMock = new Mock<ICategoryRepository>();
        _service = new CategoryService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateCategoryAsync_ValidData_CreatesCategory()
    {
        var dto = new CategoryCreateDto
        {
            CategoryName = "Electronics",
            Description = "Electronic products"
        };

        _repositoryMock
            .Setup(r => r.GetByNameAsync("Electronics"))
            .ReturnsAsync((Category?)null);

        Category? savedCategory = null;

        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Callback<Category>(category => savedCategory = category)
            .Returns(Task.CompletedTask);

        var result = await _service.CreateCategoryAsync(dto);

        Assert.Equal("Electronics", result.CategoryName);
        Assert.True(result.IsActive);
        Assert.NotNull(savedCategory);
        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Category>()), Times.Once);
    }

    [Fact]
    public async Task CreateCategoryAsync_DuplicateName_ThrowsException()
    {
        var existing = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        _repositoryMock
            .Setup(r => r.GetByNameAsync("Electronics"))
            .ReturnsAsync(existing);

        var dto = new CategoryCreateDto
        {
            CategoryName = "Electronics"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateCategoryAsync(dto));

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCategoryAsync_InvalidId_ReturnsFalse()
    {
        var dto = new CategoryUpdateDto
        {
            CategoryName = "Updated",
            IsActive = true
        };

        var result = await _service.UpdateCategoryAsync(0, dto);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteCategoryAsync_HasProducts_ThrowsException()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        _repositoryMock
            .Setup(r => r.HasProductsAsync(1))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteCategoryAsync(1));

        _repositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<Category>()), Times.Never);
    }
}
