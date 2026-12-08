using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services;
using Moq;

namespace Ecommerce_Revision.Tests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _repositoryMock;
        private readonly CategoryService _categoryService;

        public CategoryServiceTests()
        {
            _repositoryMock = new Mock<ICategoryRepository>();

            _categoryService = new CategoryService(
                _repositoryMock.Object
            );
        }

        [Fact]
        public async Task GetAllCategoriesAsync_ReturnsAllCategories()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Clothing"
                }
            };

            _repositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(categories);

            // Act
            var result = await _categoryService.GetAllCategoriesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());

            _repositoryMock.Verify(
                repo => repo.GetAllAsync(),
                Times.Once
            );
        }

        [Fact]
        public async Task GetCategoryByIdAsync_WithValidId_ReturnsCategory()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            };

            _repositoryMock
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(category);

            // Act
            var result = await _categoryService.GetCategoryByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Electronics", result.CategoryName);
        }

        [Fact]
        public async Task GetCategoryByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Act
            var result = await _categoryService.GetCategoryByIdAsync(0);

            // Assert
            Assert.Null(result);

            _repositoryMock.Verify(
                repo => repo.GetByIdAsync(It.IsAny<int>()),
                Times.Never
            );
        }

        [Fact]
        public async Task GetCategoryByIdAsync_WhenCategoryDoesNotExist_ReturnsNull()
        {
            // Arrange
            _repositoryMock
                .Setup(repo => repo.GetByIdAsync(100))
                .ReturnsAsync((Category?)null);

            // Act
            var result = await _categoryService.GetCategoryByIdAsync(100);

            // Assert
            Assert.Null(result);
        }
    }
}