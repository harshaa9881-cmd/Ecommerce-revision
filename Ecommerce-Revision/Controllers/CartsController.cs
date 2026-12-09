
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Revision.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartsController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartsController(ICartService cartService)
    {
        _cartService = cartService;
    }

    // GET: api/Carts/1
    [HttpGet("{customerId:int}")]
    public async Task<IActionResult> GetCart(int customerId)
    {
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

    // POST: api/Carts/1/items
    [HttpPost("{customerId:int}/items")]
    public async Task<IActionResult> AddItem(
        int customerId,
        AddCartItemDto dto)
    {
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

    // PUT: api/Carts/1/items/5
    [HttpPut("{customerId:int}/items/{cartItemId:int}")]
    public async Task<IActionResult> UpdateItem(
        int customerId,
        int cartItemId,
        UpdateCartItemDto dto)
    {
        try
        {
            bool updated = await _cartService.UpdateItemAsync(
                customerId,
                cartItemId,
                dto);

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

    // DELETE: api/Carts/1/items/5
    [HttpDelete("{customerId:int}/items/{cartItemId:int}")]
    public async Task<IActionResult> RemoveItem(
        int customerId,
        int cartItemId)
    {
        try
        {
            bool deleted = await _cartService.RemoveItemAsync(
                customerId,
                cartItemId);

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
