
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services.Interfaces;

namespace Ecommerce_Revision.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    // Retrieve customer's cart
    public async Task<CartResponseDto> GetCartAsync(int customerId)
    {
        await ValidateCustomerAsync(customerId);

        var cart = await _cartRepository.GetByCustomerIdAsync(customerId);

        return MapCart(cart, customerId);
    }

    // Add product to cart
    public async Task<CartResponseDto> AddItemAsync(
        int customerId,
        AddCartItemDto dto)
    {
        await ValidateCustomerAsync(customerId);

        if (dto.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var product = await _cartRepository.GetProductByIdAsync(dto.ProductId);

        if (product == null)
            throw new KeyNotFoundException("Product not found.");

        if (!product.IsActive || !product.Category.IsActive)
            throw new InvalidOperationException("Product is not available.");

        var cart = await _cartRepository.GetByCustomerIdAsync(customerId);

        var existingItem = cart?.CartItems
            .FirstOrDefault(ci => ci.ProductId == dto.ProductId);

        int requestedQuantity =
            (existingItem?.Quantity ?? 0) + dto.Quantity;

        if (product.Inventory == null ||
    requestedQuantity > product.Inventory.QuantityAvailable)
        {
            throw new InvalidOperationException(
                "Requested quantity exceeds available stock.");
        }

        if (cart == null)
        {
            cart = new Cart
            {
                CustomerId = customerId
            };

            await _cartRepository.AddCartAsync(cart);
        }

        if (existingItem != null)
        {
            existingItem.Quantity = requestedQuantity;
        }
        else
        {
            cart.CartItems.Add(new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Quantity = dto.Quantity
            });
        }

        await _cartRepository.SaveChangesAsync();

        var updatedCart =
            await _cartRepository.GetByCustomerIdAsync(customerId);

        return MapCart(updatedCart, customerId);
    }

    // Update cart item quantity
    public async Task<bool> UpdateItemAsync(
        int customerId,
        int cartItemId,
        UpdateCartItemDto dto)
    {
        if (dto.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        await ValidateCustomerAsync(customerId);

        var cart = await _cartRepository.GetByCustomerIdAsync(customerId);

        if (cart == null)
            return false;

        var item = await _cartRepository.GetCartItemAsync(
            cart.CartId,
            cartItemId);

        if (item == null)
            return false;

        var product = await _cartRepository.GetProductByIdAsync(
            item.ProductId);

        if (product == null)
            throw new KeyNotFoundException("Product not found.");

        if (!product.IsActive || !product.Category.IsActive)
            throw new InvalidOperationException("Product is not available.");

        if (product.Inventory == null ||
            dto.Quantity > product.Inventory.QuantityAvailable)
        {
            throw new InvalidOperationException(
                "Requested quantity exceeds available stock.");
        }

        item.Quantity = dto.Quantity;

        await _cartRepository.SaveChangesAsync();

        return true;
    }

    // Remove cart item
    public async Task<bool> RemoveItemAsync(
        int customerId,
        int cartItemId)
    {
        await ValidateCustomerAsync(customerId);

        var cart = await _cartRepository.GetByCustomerIdAsync(customerId);

        if (cart == null)
            return false;

        var item = await _cartRepository.GetCartItemAsync(
            cart.CartId,
            cartItemId);

        if (item == null)
            return false;

        await _cartRepository.DeleteCartItemAsync(item);

        return true;
    }

    // Validate customer
    private async Task ValidateCustomerAsync(int customerId)
    {
        if (customerId <= 0)
            throw new ArgumentException("Invalid customer ID.");

        bool exists =
            await _cartRepository.CustomerExistsAsync(customerId);

        if (!exists)
            throw new KeyNotFoundException("Customer not found.");
    }

    // Convert entity into response DTO
    private static CartResponseDto MapCart(Cart? cart, int customerId)
    {
        var response = new CartResponseDto
        {
            CartId = cart?.CartId,
            CustomerId = customerId
        };

        if (cart == null)
            return response;

        response.Items = cart.CartItems.Select(item =>
            new CartItemResponseDto
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity,
                Subtotal = item.Product.Price * item.Quantity
            }).ToList();

        response.TotalQuantity = response.Items.Sum(i => i.Quantity);

        response.TotalAmount = response.Items.Sum(i => i.Subtotal);

        return response;
    }
}
