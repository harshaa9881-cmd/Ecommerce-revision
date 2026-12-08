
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
        Assert.Equal(50, result.StockQuantity);
        Assert.Equal(1, result.CategoryId);
        Assert.True(result.IsActive);

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Product>()), Times.Once);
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
            r => r.AddAsync(It.IsAny<Product>()), Times.Never);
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
            r => r.AddAsync(It.IsAny<Product>()), Times.Never);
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
            r => r.AddAsync(It.IsAny<Product>()), Times.Never);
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
            r => r.DeleteAsync(It.IsAny<Product>()), Times.Never);
    }
}
