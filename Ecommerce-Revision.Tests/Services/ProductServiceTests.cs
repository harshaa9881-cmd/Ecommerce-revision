
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services;
using Moq;
using Xunit;

namespace Ecommerce_Revision.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _service = new ProductService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateProductAsync_ValidData_CreatesProduct()
    {
        var dto = new ProductCreateDto
        {
            ProductName = "Wireless Mouse",
            Description = "Wireless optical mouse",
            Price = 799,
            StockQuantity = 50,
            CategoryId = 1
        };

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Returns(Task.CompletedTask);

        var result = await _service.CreateProductAsync(dto);

        Assert.Equal("Wireless Mouse", result.ProductName);
        Assert.Equal(799, result.Price);
        Assert.Equal(1, result.CategoryId);
        Assert.True(result.IsActive);

        // Stock is now stored in the Inventory entity.
        Assert.NotNull(result.Inventory);
        Assert.Equal(50, result.Inventory.QuantityAvailable);
        Assert.NotEqual(default, result.Inventory.LastUpdated);

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_InvalidPrice_ThrowsException()
    {
        var dto = new ProductCreateDto
        {
            ProductName = "Wireless Mouse",
            Price = -100,
            StockQuantity = 10,
            CategoryId = 1
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateProductAsync(dto));

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_NegativeStock_ThrowsException()
    {
        var dto = new ProductCreateDto
        {
            ProductName = "Wireless Mouse",
            Price = 799,
            StockQuantity = -5,
            CategoryId = 1
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateProductAsync(dto));

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_InactiveOrMissingCategory_ThrowsException()
    {
        var dto = new ProductCreateDto
        {
            ProductName = "Wireless Mouse",
            Price = 799,
            StockQuantity = 10,
            CategoryId = 99
        };

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(99))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateProductAsync(dto));

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateProductAsync_ValidData_UpdatesInventory()
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Wireless Mouse",
            Description = "Old description",
            Price = 799,
            CategoryId = 1,
            IsActive = true,
            Inventory = new Inventory
            {
                ProductId = 1,
                QuantityAvailable = 50,
                LastUpdated = DateTime.UtcNow.AddDays(-1)
            }
        };

        var dto = new ProductUpdateDto
        {
            ProductName = "Updated Wireless Mouse",
            Description = "Updated description",
            Price = 999,
            StockQuantity = 75,
            CategoryId = 1,
            IsActive = true
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        var result = await _service.UpdateProductAsync(1, dto);

        Assert.True(result);
        Assert.Equal("Updated Wireless Mouse", product.ProductName);
        Assert.Equal(999, product.Price);

        Assert.NotNull(product.Inventory);
        Assert.Equal(75, product.Inventory.QuantityAvailable);
        Assert.True(
            product.Inventory.LastUpdated >
            DateTime.UtcNow.AddMinutes(-1));

        _repositoryMock.Verify(
            r => r.UpdateAsync(product),
            Times.Once);
    }

    [Fact]
    public async Task DeleteProductAsync_HasRelatedRecords_ThrowsException()
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Wireless Mouse"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _repositoryMock
            .Setup(r => r.HasRelatedRecordsAsync(1))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteProductAsync(1));

        _repositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task SearchProductsAsync_ValidParameters_ReturnsPagedResult()
    {
        var parameters = new ProductQueryParameters
        {
            SearchTerm = "mouse",
            CategoryId = 1,
            MinPrice = 100,
            MaxPrice = 1000,
            IsActive = true,
            SortBy = "Price",
            SortOrder = "desc",
            PageNumber = 2,
            PageSize = 5
        };

        IReadOnlyList<Product> products =
        [
            new Product
            {
                ProductId = 1,
                ProductName = "Wireless Mouse",
                Price = 799,
                Inventory = new Inventory
                {
                    ProductId = 1,
                    QuantityAvailable = 10
                }
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Gaming Mouse",
                Price = 599,
                Inventory = new Inventory
                {
                    ProductId = 2,
                    QuantityAvailable = 5
                }
            }
        ];

        _repositoryMock
            .Setup(r => r.SearchAsync(parameters))
            .ReturnsAsync((products, 12));

        var result = await _service.SearchProductsAsync(parameters);

        var resultItems = result.Items.ToList();

        Assert.Equal(2, resultItems.Count);
        Assert.Equal(12, result.TotalCount);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(5, result.PageSize);
        Assert.Equal("Wireless Mouse", resultItems[0].ProductName);

        _repositoryMock.Verify(
            r => r.SearchAsync(parameters),
            Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task SearchProductsAsync_InvalidPageNumber_ThrowsArgumentException(
        int pageNumber)
    {
        var parameters = new ProductQueryParameters
        {
            PageNumber = pageNumber
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(parameters));

        _repositoryMock.Verify(
            r => r.SearchAsync(It.IsAny<ProductQueryParameters>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task SearchProductsAsync_InvalidPageSize_ThrowsArgumentException(
        int pageSize)
    {
        var parameters = new ProductQueryParameters
        {
            PageSize = pageSize
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(parameters));

        _repositoryMock.Verify(
            r => r.SearchAsync(It.IsAny<ProductQueryParameters>()),
            Times.Never);
    }

    [Fact]
    public async Task SearchProductsAsync_InvalidCategoryId_ThrowsArgumentException()
    {
        var parameters = new ProductQueryParameters
        {
            CategoryId = 0
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(parameters));

        _repositoryMock.Verify(
            r => r.SearchAsync(It.IsAny<ProductQueryParameters>()),
            Times.Never);
    }

    [Fact]
    public async Task SearchProductsAsync_NegativeMinimumPrice_ThrowsArgumentException()
    {
        var parameters = new ProductQueryParameters
        {
            MinPrice = -1
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(parameters));

        _repositoryMock.Verify(
            r => r.SearchAsync(It.IsAny<ProductQueryParameters>()),
            Times.Never);
    }

    [Fact]
    public async Task SearchProductsAsync_NegativeMaximumPrice_ThrowsArgumentException()
    {
        var parameters = new ProductQueryParameters
        {
            MaxPrice = -1
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(parameters));

        _repositoryMock.Verify(
            r => r.SearchAsync(It.IsAny<ProductQueryParameters>()),
            Times.Never);
    }

    [Fact]
    public async Task SearchProductsAsync_MinimumPriceGreaterThanMaximum_ThrowsArgumentException()
    {
        var parameters = new ProductQueryParameters
        {
            MinPrice = 1000,
            MaxPrice = 500
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(parameters));

        _repositoryMock.Verify(
            r => r.SearchAsync(It.IsAny<ProductQueryParameters>()),
            Times.Never);
    }

    [Theory]
    [InlineData("InvalidColumn")]
    [InlineData("")]
    public async Task SearchProductsAsync_InvalidSortColumn_ThrowsArgumentException(
        string sortBy)
    {
        var parameters = new ProductQueryParameters
        {
            SortBy = sortBy
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(parameters));

        _repositoryMock.Verify(
            r => r.SearchAsync(It.IsAny<ProductQueryParameters>()),
            Times.Never);
    }

    [Theory]
    [InlineData("sideways")]
    [InlineData("")]
    public async Task SearchProductsAsync_InvalidSortOrder_ThrowsArgumentException(
        string sortOrder)
    {
        var parameters = new ProductQueryParameters
        {
            SortOrder = sortOrder
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(parameters));

        _repositoryMock.Verify(
            r => r.SearchAsync(It.IsAny<ProductQueryParameters>()),
            Times.Never);
    }
}
