
using System.Security.Claims;
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Revision.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Customer")]
public class CartsController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartsController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private bool IsRequestingOwnCart(int customerId)
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return int.TryParse(claim, out int authenticatedCustomerId)
            && authenticatedCustomerId == customerId;
    }

    [HttpGet("{customerId:int}")]
    public async Task<IActionResult> GetCart(int customerId)
    {
        if (!IsRequestingOwnCart(customerId))
            return Forbid();

        try
        {
            var cart = await _cartService.GetCartAsync(customerId);
            return Ok(cart);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{customerId:int}/items")]
    public async Task<IActionResult> AddItem(
        int customerId,
        AddCartItemDto dto)
    {
        if (!IsRequestingOwnCart(customerId))
            return Forbid();

        try
        {
            var cart = await _cartService.AddItemAsync(customerId, dto);
            return Ok(cart);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{customerId:int}/items/{cartItemId:int}")]
    public async Task<IActionResult> UpdateItem(
        int customerId,
        int cartItemId,
        UpdateCartItemDto dto)
    {
        if (!IsRequestingOwnCart(customerId))
            return Forbid();

        try
        {
            bool updated = await _cartService.UpdateItemAsync(
                customerId, cartItemId, dto);

            if (!updated)
                return NotFound(new { message = "Cart item not found." });

            return Ok(new { message = "Cart item updated successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{customerId:int}/items/{cartItemId:int}")]
    public async Task<IActionResult> RemoveItem(
        int customerId,
        int cartItemId)
    {
        if (!IsRequestingOwnCart(customerId))
            return Forbid();

        try
        {
            bool deleted = await _cartService.RemoveItemAsync(
                customerId, cartItemId);

            if (!deleted)
                return NotFound(new { message = "Cart item not found." });

            return Ok(new { message = "Cart item removed successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
