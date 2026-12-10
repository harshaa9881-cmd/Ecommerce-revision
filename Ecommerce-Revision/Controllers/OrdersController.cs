
using System.Security.Claims;
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Revision.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private int GetCustomerId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(claim, out int customerId))
            throw new UnauthorizedAccessException(
                "Invalid customer authentication.");

        return customerId;
    }

    // POST: api/Orders/checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        CheckoutRequestDto dto)
    {
        try
        {
            var order = await _orderService.CheckoutAsync(
                GetCustomerId(), dto);

            return CreatedAtAction(
                nameof(GetOrderDetails),
                new { orderId = order.OrderId },
                order);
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

    // GET: api/Orders
    [HttpGet]
    public async Task<IActionResult> GetOrderHistory()
    {
        try
        {
            var orders = await _orderService.GetOrderHistoryAsync(
                GetCustomerId());

            return Ok(orders);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/Orders/5
    [HttpGet("{orderId:int}")]
    public async Task<IActionResult> GetOrderDetails(int orderId)
    {
        try
        {
            var order = await _orderService.GetOrderDetailsAsync(
                GetCustomerId(), orderId);

            if (order == null)
                return NotFound(new { message = "Order not found." });

            return Ok(order);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/Orders/5/cancel
    [HttpPost("{orderId:int}/cancel")]
    public async Task<IActionResult> CancelOrder(int orderId)
    {
        try
        {
            bool cancelled = await _orderService.CancelOrderAsync(
                GetCustomerId(), orderId);

            if (!cancelled)
                return NotFound(new { message = "Order not found." });

            return Ok(new
            {
                message = "Order cancelled successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
