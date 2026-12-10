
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

    [Fact]
    public async Task CreateCategoryAsync_EmptyName_ThrowsArgumentException()
    {
        var dto = new CategoryCreateDto
        {
            CategoryName = "   ",
            Description = "Test category"
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateCategoryAsync(dto));

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ValidData_UpdatesCategory()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Old description",
            IsActive = true
        };

        var dto = new CategoryUpdateDto
        {
            CategoryName = "  Gadgets  ",
            Description = "  Updated description  ",
            IsActive = false
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        _repositoryMock
            .Setup(r => r.GetByNameAsync("Gadgets"))
            .ReturnsAsync(category);

        _repositoryMock
            .Setup(r => r.UpdateAsync(category))
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateCategoryAsync(1, dto);

        Assert.True(result);
        Assert.Equal("Gadgets", category.CategoryName);
        Assert.Equal("Updated description", category.Description);
        Assert.False(category.IsActive);

        _repositoryMock.Verify(
            r => r.UpdateAsync(category),
            Times.Once);
    }

    [Fact]
    public async Task UpdateCategoryAsync_DuplicateName_ThrowsException()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var anotherCategory = new Category
        {
            CategoryId = 2,
            CategoryName = "Books"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        _repositoryMock
            .Setup(r => r.GetByNameAsync("Books"))
            .ReturnsAsync(anotherCategory);

        var dto = new CategoryUpdateDto
        {
            CategoryName = "Books",
            Description = "Updated"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateCategoryAsync(1, dto));

        _repositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateCategoryAsync_EmptyName_ThrowsArgumentException()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        var dto = new CategoryUpdateDto
        {
            CategoryName = "   "
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateCategoryAsync(1, dto));

        _repositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteCategoryAsync_WithoutProducts_DeletesCategory()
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
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(r => r.DeleteAsync(category))
            .Returns(Task.CompletedTask);

        var result = await _service.DeleteCategoryAsync(1);

        Assert.True(result);

        _repositoryMock.Verify(
            r => r.DeleteAsync(category),
            Times.Once);
    }

    [Fact]
    public async Task DeleteCategoryAsync_MissingCategory_ReturnsFalse()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        var result = await _service.DeleteCategoryAsync(99);

        Assert.False(result);

        _repositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<Category>()),
            Times.Never);
    }

}
