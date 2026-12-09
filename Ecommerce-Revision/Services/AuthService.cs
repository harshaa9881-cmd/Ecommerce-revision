using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce_Revision.Services;

public class AuthService : IAuthService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IPasswordHasher<Customer> _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        ICustomerRepository customerRepository,
        IPasswordHasher<Customer> passwordHasher,
        ITokenService tokenService)
    {
        _customerRepository = customerRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto?> RegisterAsync(
        RegisterRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var existingCustomer =
            await _customerRepository.GetByEmailAsync(email);

        if (existingCustomer is not null)
        {
            return null;
        }

        var customer = new Customer
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber)
                ? null
                : dto.PhoneNumber.Trim(),
            Role = "Customer",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        customer.PasswordHash = _passwordHasher.HashPassword(
            customer,
            dto.Password);

        await _customerRepository.AddAsync(customer);
        await _customerRepository.SaveChangesAsync();

        return CreateAuthResponse(customer);
    }

    public async Task<AuthResponseDto?> LoginAsync(
        LoginRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var customer =
            await _customerRepository.GetByEmailAsync(email);

        if (customer is null || !customer.IsActive)
        {
            return null;
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(
            customer,
            customer.PasswordHash,
            dto.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return CreateAuthResponse(customer);
    }

    private AuthResponseDto CreateAuthResponse(Customer customer)
    {
        var token = _tokenService.GenerateToken(
            customer,
            out var expiresAt);

        return new AuthResponseDto
        {
            CustomerId = customer.CustomerId,
            FullName = customer.FullName,
            Email = customer.Email,
            Role = customer.Role,
            Token = token,
            ExpiresAt = expiresAt
        };
    }
}