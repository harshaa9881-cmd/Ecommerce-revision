
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services;
using Moq;

namespace Ecommerce_Revision.Tests.Services;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> _cartRepositoryMock;
    private readonly CartService _cartService;

    public CartServiceTests()
    {
        _cartRepositoryMock = new Mock<ICartRepository>();
        _cartService = new CartService(_cartRepositoryMock.Object);

        _cartRepositoryMock
            .Setup(r => r.CustomerExistsAsync(1))
            .ReturnsAsync(true);
    }

    [Fact]
    public async Task GetCartAsync_ExistingCart_ReturnsCartWithTotals()
    {
        // Arrange
        var product = CreateProduct();
        var cart = new Cart
        {
            CartId = 10,
            CustomerId = 1,
            CartItems =
            [
                new CartItem
                {
                    CartItemId = 100,
                    CartId = 10,
                    ProductId = product.ProductId,
                    Quantity = 2,
                    Product = product
                }
            ]
        };

        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync(cart);

        // Act
        var result = await _cartService.GetCartAsync(1);

        // Assert
        Assert.Equal(10, result.CartId);
        Assert.Equal(1, result.CustomerId);
        Assert.Single(result.Items);
        Assert.Equal(2, result.TotalQuantity);
        Assert.Equal(200m, result.TotalAmount);
        Assert.Equal(100m, result.Items[0].UnitPrice);
        Assert.Equal(200m, result.Items[0].Subtotal);
    }

    [Fact]
    public async Task GetCartAsync_CustomerDoesNotExist_ThrowsKeyNotFoundException()
    {
        // Arrange
        _cartRepositoryMock
            .Setup(r => r.CustomerExistsAsync(99))
            .ReturnsAsync(false);

        // Act and Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _cartService.GetCartAsync(99));
    }

    [Fact]
    public async Task AddItemAsync_ExistingItem_IncreasesQuantity()
    {
        // Arrange
        var product = CreateProduct();
        var existingItem = new CartItem
        {
            CartItemId = 100,
            CartId = 10,
            ProductId = product.ProductId,
            Quantity = 2,
            Product = product
        };

        var cart = new Cart
        {
            CartId = 10,
            CustomerId = 1,
            CartItems = [existingItem]
        };

        _cartRepositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync(cart);

        // Act
        var result = await _cartService.AddItemAsync(
            1,
            new AddCartItemDto
            {
                ProductId = 1,
                Quantity = 3
            });

        // Assert
        Assert.Equal(5, existingItem.Quantity);
        Assert.Equal(5, result.TotalQuantity);
        Assert.Equal(500m, result.TotalAmount);

        _cartRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task AddItemAsync_QuantityExceedsStock_ThrowsInvalidOperationException()
    {
        // Arrange
        var product = CreateProduct(stockQuantity: 3);

        var cart = new Cart
        {
            CartId = 10,
            CustomerId = 1
        };

        _cartRepositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync(cart);

        // Act and Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddItemAsync(
                1,
                new AddCartItemDto
                {
                    ProductId = 1,
                    Quantity = 5
                }));

        _cartRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_InactiveProduct_ThrowsInvalidOperationException()
    {
        // Arrange
        var product = CreateProduct(isActive: false);

        _cartRepositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        // Act and Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddItemAsync(
                1,
                new AddCartItemDto
                {
                    ProductId = 1,
                    Quantity = 1
                }));
    }

    [Fact]
    public async Task UpdateItemAsync_ValidQuantity_UpdatesCartItem()
    {
        // Arrange
        var product = CreateProduct(stockQuantity: 10);

        var cart = new Cart
        {
            CartId = 10,
            CustomerId = 1
        };

        var cartItem = new CartItem
        {
            CartItemId = 100,
            CartId = 10,
            ProductId = 1,
            Quantity = 2,
            Product = product
        };

        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemAsync(10, 100))
            .ReturnsAsync(cartItem);

        _cartRepositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        // Act
        var result = await _cartService.UpdateItemAsync(
            1,
            100,
            new UpdateCartItemDto { Quantity = 5 });

        // Assert
        Assert.True(result);
        Assert.Equal(5, cartItem.Quantity);

        _cartRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task RemoveItemAsync_ExistingItem_RemovesCartItem()
    {
        // Arrange
        var cart = new Cart
        {
            CartId = 10,
            CustomerId = 1
        };

        var cartItem = new CartItem
        {
            CartItemId = 100,
            CartId = 10,
            ProductId = 1,
            Quantity = 2
        };

        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemAsync(10, 100))
            .ReturnsAsync(cartItem);

        // Act
        var result = await _cartService.RemoveItemAsync(1, 100);

        // Assert
        Assert.True(result);

        _cartRepositoryMock.Verify(
            r => r.DeleteCartItemAsync(cartItem),
            Times.Once);
    }

    [Fact]
    public async Task GetCartAsync_InvalidCustomerId_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _cartService.GetCartAsync(0));

        _cartRepositoryMock.Verify(
            r => r.CustomerExistsAsync(0),
            Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_ZeroQuantity_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _cartService.AddItemAsync(
                1,
                new AddCartItemDto
                {
                    ProductId = 1,
                    Quantity = 0
                }));

        _cartRepositoryMock.Verify(
            r => r.GetProductByIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_ProductDoesNotExist_ThrowsKeyNotFoundException()
    {
        _cartRepositoryMock
            .Setup(r => r.GetProductByIdAsync(99))
            .ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _cartService.AddItemAsync(
                1,
                new AddCartItemDto
                {
                    ProductId = 99,
                    Quantity = 1
                }));

        _cartRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_InactiveCategory_ThrowsInvalidOperationException()
    {
        var product = CreateProduct();

        product.Category.IsActive = false;

        _cartRepositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddItemAsync(
                1,
                new AddCartItemDto
                {
                    ProductId = 1,
                    Quantity = 1
                }));

        _cartRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateItemAsync_ZeroQuantity_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _cartService.UpdateItemAsync(
                1,
                100,
                new UpdateCartItemDto { Quantity = 0 }));

        _cartRepositoryMock.Verify(
            r => r.GetByCustomerIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateItemAsync_CartDoesNotExist_ReturnsFalse()
    {
        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync((Cart?)null);

        var result = await _cartService.UpdateItemAsync(
            1,
            100,
            new UpdateCartItemDto { Quantity = 2 });

        Assert.False(result);

        _cartRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateItemAsync_ItemDoesNotExist_ReturnsFalse()
    {
        var cart = new Cart
        {
            CartId = 10,
            CustomerId = 1
        };

        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemAsync(10, 999))
            .ReturnsAsync((CartItem?)null);

        var result = await _cartService.UpdateItemAsync(
            1,
            999,
            new UpdateCartItemDto { Quantity = 2 });

        Assert.False(result);

        _cartRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateItemAsync_QuantityExceedsStock_ThrowsInvalidOperationException()
    {
        var product = CreateProduct(stockQuantity: 3);

        var cart = new Cart
        {
            CartId = 10,
            CustomerId = 1
        };

        var cartItem = new CartItem
        {
            CartItemId = 100,
            CartId = 10,
            ProductId = 1,
            Quantity = 1,
            Product = product
        };

        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemAsync(10, 100))
            .ReturnsAsync(cartItem);

        _cartRepositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.UpdateItemAsync(
                1,
                100,
                new UpdateCartItemDto { Quantity = 5 }));

        Assert.Equal(1, cartItem.Quantity);

        _cartRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateItemAsync_InactiveCategory_ThrowsInvalidOperationException()
    {
        var product = CreateProduct();
        product.Category.IsActive = false;

        var cart = new Cart
        {
            CartId = 10,
            CustomerId = 1
        };

        var cartItem = new CartItem
        {
            CartItemId = 100,
            CartId = 10,
            ProductId = 1,
            Quantity = 1,
            Product = product
        };

        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemAsync(10, 100))
            .ReturnsAsync(cartItem);

        _cartRepositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.UpdateItemAsync(
                1,
                100,
                new UpdateCartItemDto { Quantity = 2 }));

        _cartRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task RemoveItemAsync_CartDoesNotExist_ReturnsFalse()
    {
        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync((Cart?)null);

        var result = await _cartService.RemoveItemAsync(1, 100);

        Assert.False(result);

        _cartRepositoryMock.Verify(
            r => r.DeleteCartItemAsync(It.IsAny<CartItem>()),
            Times.Never);
    }

    [Fact]
    public async Task RemoveItemAsync_ItemDoesNotExist_ReturnsFalse()
    {
        var cart = new Cart
        {
            CartId = 10,
            CustomerId = 1
        };

        _cartRepositoryMock
            .Setup(r => r.GetByCustomerIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetCartItemAsync(10, 999))
            .ReturnsAsync((CartItem?)null);

        var result = await _cartService.RemoveItemAsync(1, 999);

        Assert.False(result);

        _cartRepositoryMock.Verify(
            r => r.DeleteCartItemAsync(It.IsAny<CartItem>()),
            Times.Never);
    }

    private static Product CreateProduct(
    int stockQuantity = 10,
    bool isActive = true)
    {
        return new Product
        {
            ProductId = 1,
            CategoryId = 1,
            ProductName = "Test Product",
            Description = "Product used for unit testing",
            Price = 100m,
            IsActive = isActive,

            Inventory = new Inventory
            {
                ProductId = 1,
                QuantityAvailable = stockQuantity,
                LastUpdated = DateTime.UtcNow
            },

            Category = new Category
            {
                CategoryId = 1,
                CategoryName = "Test Category",
                IsActive = true
            }
        };
    }
}
