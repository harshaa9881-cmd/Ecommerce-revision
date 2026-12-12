
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Enums;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;

namespace Ecommerce_Revision.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repositoryMock;
    private readonly Mock<IDbContextTransaction> _transactionMock;
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _repositoryMock = new Mock<IOrderRepository>();
        _transactionMock = new Mock<IDbContextTransaction>();

        _transactionMock
            .Setup(t => t.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _transactionMock
            .Setup(t => t.RollbackAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.BeginTransactionAsync())
            .ReturnsAsync(_transactionMock.Object);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        _service = new OrderService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CheckoutAsync_ValidCart_CreatesOrderAndReducesStock()
    {
        // Arrange
        var cart = CreateCart(stock: 10, quantity: 2);
        Order? savedOrder = null;

        SetupValidCheckout(cart);

        _repositoryMock
            .Setup(r => r.AddOrderAsync(It.IsAny<Order>()))
            .Callback<Order>(order =>
            {
                order.OrderId = 1;
                savedOrder = order;
            })
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CheckoutAsync(1, CreateCheckoutRequest());

        // Assert
        Assert.NotNull(savedOrder);
        Assert.Equal(1, result.OrderId);
        Assert.Equal(200m, result.TotalAmount);
        Assert.Equal(OrderStatus.Confirmed, result.OrderStatus);
        Assert.Equal(PaymentStatus.Successful, result.PaymentStatus);
        Assert.Single(result.Items);
        Assert.Equal("Test Product", result.Items[0].ProductName);

        Assert.Equal(
            8,
            cart.CartItems.First().Product.Inventory.QuantityAvailable);
        Assert.Single(savedOrder.OrderItems);
        Assert.Equal(100m, savedOrder.OrderItems.First().UnitPrice);

        _repositoryMock.Verify(
            r => r.ClearCartItems(cart), Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CheckoutAsync_EmptyCart_ThrowsExceptionAndRollsBack()
    {
        // Arrange
        SetupValidCheckout(new Cart());

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(1, CreateCheckoutRequest()));

        // Assert
        Assert.Equal("Your cart is empty.", exception.Message);

        _repositoryMock.Verify(
            r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);

        _transactionMock.Verify(
            t => t.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CheckoutAsync_InsufficientStock_ThrowsExceptionAndRollsBack()
    {
        // Arrange
        var cart = CreateCart(stock: 1, quantity: 2);
        SetupValidCheckout(cart);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(1, CreateCheckoutRequest()));

        // Assert
        Assert.Contains("Insufficient stock", exception.Message);
        Assert.Equal(
            1,
            cart.CartItems.First().Product.Inventory.QuantityAvailable);

        _repositoryMock.Verify(
            r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);

        _transactionMock.Verify(
            t => t.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CheckoutAsync_CashOnDelivery_CreatesPendingPayment()
    {
        // Arrange
        var cart = CreateCart();
        Order? savedOrder = null;

        SetupValidCheckout(cart);

        _repositoryMock
            .Setup(r => r.AddOrderAsync(It.IsAny<Order>()))
            .Callback<Order>(order => savedOrder = order)
            .Returns(Task.CompletedTask);

        var request = CreateCheckoutRequest();
        request.PaymentMethod = PaymentMethod.CashOnDelivery;

        // Act
        var result = await _service.CheckoutAsync(1, request);

        // Assert
        Assert.NotNull(savedOrder);
        Assert.Equal(OrderStatus.Pending, result.OrderStatus);
        Assert.Equal(PaymentStatus.Pending, result.PaymentStatus);
        Assert.Equal(PaymentMethod.CashOnDelivery, result.PaymentMethod);
    }

    [Fact]
    public async Task CheckoutAsync_InactiveProduct_RejectsCheckout()
    {
        // Arrange
        var cart = CreateCart();
        cart.CartItems.First().Product.IsActive = false;
        SetupValidCheckout(cart);

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(1, CreateCheckoutRequest()));

        // Assert
        _repositoryMock.Verify(
            r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_UnknownCustomer_ThrowsNotFoundException()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.CustomerExistsAsync(99))
            .ReturnsAsync(false);

        // Act
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.CheckoutAsync(99, CreateCheckoutRequest()));

        // Assert
        _repositoryMock.Verify(
            r => r.GetCartForCheckoutAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetOrderHistoryAsync_ValidCustomer_ReturnsOrders()
    {
        // Arrange
        var orders = new List<Order>
        {
            CreateOrder()
        };

        _repositoryMock
            .Setup(r => r.CustomerExistsAsync(1))
            .ReturnsAsync(true);

        _repositoryMock
            .Setup(r => r.GetOrdersByCustomerAsync(1))
            .ReturnsAsync(orders);

        // Act
        var result = (await _service.GetOrderHistoryAsync(1)).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(1, result[0].OrderId);
        Assert.Equal(200m, result[0].TotalAmount);
        Assert.Equal("Test Product", result[0].Items[0].ProductName);
    }

    [Fact]
    public async Task GetOrderDetailsAsync_OrderExists_ReturnsOrder()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetOrderByIdAsync(1, 1))
            .ReturnsAsync(CreateOrder());

        // Act
        var result = await _service.GetOrderDetailsAsync(1, 1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.OrderId);
        Assert.Equal(200m, result.TotalAmount);
        Assert.Equal(2, result.Items[0].Quantity);
    }

    [Fact]
    public async Task GetOrderDetailsAsync_OrderDoesNotBelongToCustomer_ReturnsNull()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetOrderByIdAsync(2, 1))
            .ReturnsAsync((Order?)null);

        // Act
        var result = await _service.GetOrderDetailsAsync(2, 1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CancelOrderAsync_PendingOrder_RestoresStockAndRefundsPayment()
    {
        // Arrange
        var order = CreateOrder();
        order.OrderStatus = OrderStatus.Pending;
        order.Payment!.PaymentStatus = PaymentStatus.Successful;

        var product = order.OrderItems.First().Product;
        product.Inventory.QuantityAvailable = 5;

        _repositoryMock
            .Setup(r => r.GetOrderForCancellationAsync(1, 1))
            .ReturnsAsync(order);

        // Act
        var result = await _service.CancelOrderAsync(1, 1);

        // Assert
        Assert.True(result);
        Assert.Equal(OrderStatus.Cancelled, order.OrderStatus);
        Assert.Equal(PaymentStatus.Refunded, order.Payment.PaymentStatus);
        Assert.Equal(7, product.Inventory.QuantityAvailable);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_ShippedOrder_RejectsCancellation()
    {
        // Arrange
        var order = CreateOrder();
        order.OrderStatus = OrderStatus.Shipped;

        _repositoryMock
            .Setup(r => r.GetOrderForCancellationAsync(1, 1))
            .ReturnsAsync(order);

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CancelOrderAsync(1, 1));

        // Assert
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);

        _transactionMock.Verify(
            t => t.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_OrderNotFound_ReturnsFalse()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetOrderForCancellationAsync(1, 99))
            .ReturnsAsync((Order?)null);

        // Act
        var result = await _service.CancelOrderAsync(1, 99);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_SaveChangesFails_RollsBackTransaction()
    {
        // Arrange
        var cart = CreateCart();
        SetupValidCheckout(cart);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .ThrowsAsync(new InvalidOperationException("Database failure"));

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(1, CreateCheckoutRequest()));

        // Assert
        _transactionMock.Verify(
            t => t.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private void SetupValidCheckout(Cart cart)
    {
        _repositoryMock
            .Setup(r => r.CustomerExistsAsync(1))
            .ReturnsAsync(true);

        _repositoryMock
            .Setup(r => r.GetCartForCheckoutAsync(1))
            .ReturnsAsync(cart);

        _repositoryMock
            .Setup(r => r.AddAddressAsync(It.IsAny<Address>()))
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.AddOrderAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);
    }

    private static CheckoutRequestDto CreateCheckoutRequest()
    {
        return new CheckoutRequestDto
        {
            AddressLine = "12 Test Street",
            City = "Chennai",
            State = "Tamil Nadu",
            PostalCode = "600001",
            Country = "India",
            PaymentMethod = PaymentMethod.Card
        };
    }

    private static Cart CreateCart(int stock = 10, int quantity = 2)
    {
        var product = new Product
        {
            ProductId = 1,
            CategoryId = 1,
            ProductName = "Test Product",
            Price = 100m,
            Inventory = new Inventory
            {
                ProductId = 1,
                QuantityAvailable = stock,
                LastUpdated = DateTime.UtcNow
            },
            IsActive = true,
            Category = new Category
            {
                CategoryId = 1,
                CategoryName = "Test Category",
                IsActive = true
            }
        };

        return new Cart
        {
            CartId = 1,
            CustomerId = 1,
            CartItems =
            [
                new CartItem
                {
                    CartItemId = 1,
                    CartId = 1,
                    ProductId = 1,
                    Quantity = quantity,
                    Product = product
                }
            ]
        };
    }
    [Fact]
    public async Task CheckoutAsync_SimulatedPaymentFailure_CreatesPendingOrder()
    {
        var cart = CreateCart();
        Order? savedOrder = null;

        SetupValidCheckout(cart);

        _repositoryMock
            .Setup(r => r.AddOrderAsync(It.IsAny<Order>()))
            .Callback<Order>(order =>
            {
                order.OrderId = 1;
                savedOrder = order;
            })
            .Returns(Task.CompletedTask);

        var request = CreateCheckoutRequest();
        request.SimulatePaymentFailure = true;

        var result = await _service.CheckoutAsync(1, request);

        Assert.NotNull(savedOrder);
        Assert.Equal(OrderStatus.Pending, result.OrderStatus);
        Assert.Equal(PaymentStatus.Failed, result.PaymentStatus);
        Assert.Equal(PaymentStatus.Failed, savedOrder.Payment!.PaymentStatus);
    }
    private static Order CreateOrder()
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Test Product",
            Price = 100m,
            Inventory = new Inventory
            {
                ProductId = 1,
                QuantityAvailable = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        return new Order
        {
            OrderId = 1,
            CustomerId = 1,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 200m,
            OrderStatus = OrderStatus.Confirmed,
            ShippingAddress = new Address
            {
                AddressLine = "12 Test Street",
                City = "Chennai",
                State = "Tamil Nadu",
                PostalCode = "600001",
                Country = "India"
            },
            Payment = new Payment
            {
                Amount = 200m,
                PaymentMethod = PaymentMethod.Card,
                PaymentStatus = PaymentStatus.Successful
            },
            OrderItems =
            [
                new OrderItem
                {
                    OrderItemId = 1,
                    ProductId = 1,
                    Quantity = 2,
                    UnitPrice = 100m,
                    Product = product
                }
            ]
        };
    }
}
