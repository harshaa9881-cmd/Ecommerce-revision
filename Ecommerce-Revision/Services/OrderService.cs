
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Enums;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services.Interfaces;

namespace Ecommerce_Revision.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderResponseDto> CheckoutAsync(
        int customerId,
        CheckoutRequestDto dto)
    {
        if (customerId <= 0)
            throw new ArgumentException("Invalid customer.");

        if (!Enum.IsDefined(dto.PaymentMethod))
            throw new ArgumentException("Invalid payment method.");

        // Validate delivery address.
        if (string.IsNullOrWhiteSpace(dto.AddressLine) ||
            string.IsNullOrWhiteSpace(dto.City) ||
            string.IsNullOrWhiteSpace(dto.State) ||
            string.IsNullOrWhiteSpace(dto.PostalCode) ||
            string.IsNullOrWhiteSpace(dto.Country))
        {
            throw new ArgumentException(
                "All delivery address fields are required.");
        }

        await using var transaction =
            await _repository.BeginTransactionAsync();

        try
        {
            if (!await _repository.CustomerExistsAsync(customerId))
                throw new KeyNotFoundException("Customer not found.");

            var cart = await _repository.GetCartForCheckoutAsync(customerId);

            if (cart == null || cart.CartItems.Count == 0)
                throw new InvalidOperationException("Your cart is empty.");

            // Validate every cart item before creating the order.
            foreach (var item in cart.CartItems)
            {
                if (item.Quantity <= 0)
                    throw new InvalidOperationException(
                        "Invalid cart quantity.");

                if (!item.Product.IsActive ||
                    !item.Product.Category.IsActive)
                {
                    throw new InvalidOperationException(
                        $"{item.Product.ProductName} is unavailable.");
                }

                if (item.Product.Inventory == null ||
                    item.Product.Inventory.QuantityAvailable < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for {item.Product.ProductName}.");
                }
            }

            var address = new Address
            {
                CustomerId = customerId,
                AddressLine = dto.AddressLine.Trim(),
                City = dto.City.Trim(),
                State = dto.State.Trim(),
                PostalCode = dto.PostalCode.Trim(),
                Country = dto.Country.Trim()
            };

            await _repository.AddAddressAsync(address);

            decimal totalAmount = cart.CartItems.Sum(
                item => item.Product.Price * item.Quantity);

            if (totalAmount <= 0)
                throw new InvalidOperationException(
                    "Order amount must be greater than zero.");

            // Determine payment result.
            bool isCashOnDelivery =
                dto.PaymentMethod == PaymentMethod.CashOnDelivery;

            bool paymentFailed =
                !isCashOnDelivery && dto.SimulatePaymentFailure;

            // Create order based on payment result.
            var order = new Order
            {
                CustomerId = customerId,
                ShippingAddress = address,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                OrderStatus = !isCashOnDelivery && !paymentFailed
                    ? OrderStatus.Confirmed
                    : OrderStatus.Pending
            };

            foreach (var item in cart.CartItems)
            {
                // Deduct stock inside the transaction.
                item.Product.Inventory.QuantityAvailable -= item.Quantity;
                item.Product.Inventory.LastUpdated = DateTime.UtcNow;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price,
                    Product = item.Product
                });
            }

            // Create payment record.
            order.Payment = new Payment
            {
                Amount = totalAmount,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = isCashOnDelivery
                    ? PaymentStatus.Pending
                    : paymentFailed
                        ? PaymentStatus.Failed
                        : PaymentStatus.Successful
            };

            order.Shipment = new Shipment
            {
                ShipmentStatus = ShipmentStatus.Pending
            };

            await _repository.AddOrderAsync(order);

            // Remove cart items only after order data is prepared.
            _repository.ClearCartItems(cart);

            await _repository.SaveChangesAsync();
            await transaction.CommitAsync();

            return MapOrder(order);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<OrderResponseDto>> GetOrderHistoryAsync(
        int customerId)
    {
        if (customerId <= 0)
            throw new ArgumentException("Invalid customer.");

        if (!await _repository.CustomerExistsAsync(customerId))
            throw new KeyNotFoundException("Customer not found.");

        var orders =
            await _repository.GetOrdersByCustomerAsync(customerId);

        return orders.Select(MapOrder);
    }

    public async Task<OrderResponseDto?> GetOrderDetailsAsync(
        int customerId,
        int orderId)
    {
        if (customerId <= 0 || orderId <= 0)
            throw new ArgumentException("Invalid customer or order ID.");

        var order =
            await _repository.GetOrderByIdAsync(customerId, orderId);

        return order == null ? null : MapOrder(order);
    }

    public async Task<bool> CancelOrderAsync(
        int customerId,
        int orderId)
    {
        if (customerId <= 0 || orderId <= 0)
            throw new ArgumentException("Invalid customer or order ID.");

        await using var transaction =
            await _repository.BeginTransactionAsync();

        try
        {
            var order =
                await _repository.GetOrderForCancellationAsync(
                    customerId, orderId);

            if (order == null)
                return false;

            if (order.OrderStatus is OrderStatus.Shipped
                or OrderStatus.Delivered
                or OrderStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    "This order cannot be cancelled.");
            }

            // Restore the stock reserved during checkout.
            foreach (var item in order.OrderItems)
            {
                item.Product.Inventory.QuantityAvailable += item.Quantity;
                item.Product.Inventory.LastUpdated = DateTime.UtcNow;
            }

            order.OrderStatus = OrderStatus.Cancelled;

            if (order.Payment?.PaymentStatus == PaymentStatus.Successful)
            {
                // Simulated refund.
                order.Payment.PaymentStatus = PaymentStatus.Refunded;
            }

            await _repository.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static OrderResponseDto MapOrder(Order order)
    {
        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,

            AddressLine = order.ShippingAddress?.AddressLine ?? string.Empty,
            City = order.ShippingAddress?.City ?? string.Empty,
            State = order.ShippingAddress?.State ?? string.Empty,
            PostalCode = order.ShippingAddress?.PostalCode ?? string.Empty,
            Country = order.ShippingAddress?.Country ?? string.Empty,

            PaymentMethod = order.Payment?.PaymentMethod
                ?? PaymentMethod.CashOnDelivery,

            PaymentStatus = order.Payment?.PaymentStatus
                ?? PaymentStatus.Pending,

            Items = order.OrderItems.Select(item =>
                new OrderItemResponseDto
                {
                    OrderItemId = item.OrderItemId,
                    ProductId = item.ProductId,
                    ProductName = item.Product.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.Quantity * item.UnitPrice
                }).ToList()
        };
    }
}
