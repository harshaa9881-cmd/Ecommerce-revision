using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Revision.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequestDto dto)
    {
        var result = await _authService.RegisterAsync(dto);

        if (result is null)
        {
            return Conflict(new
            {
                message = "An account with this email already exists."
            });
        }

        return Created("/api/auth/login", result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);

        if (result is null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        return Ok(result);
    }
}