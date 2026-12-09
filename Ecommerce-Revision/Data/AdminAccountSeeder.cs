
using Ecommerce_Revision.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Revision.Data;

public class AdminAccountSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<Customer> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AdminAccountSeeder(
        ApplicationDbContext context,
        IPasswordHasher<Customer> passwordHasher,
        IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        var email = _configuration["Admin:Email"];
        var password = _configuration["Admin:Password"];

        // Admin seeding is optional when credentials are not configured.
        if (string.IsNullOrWhiteSpace(email) &&
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Both Admin:Email and Admin:Password must be configured.");
        }

        if (password.Length < 12)
        {
            throw new InvalidOperationException(
                "Admin password must contain at least 12 characters.");
        }

        email = email.Trim().ToLowerInvariant();

        var existingAdmin = await _context.Customers
            .FirstOrDefaultAsync(c => c.Email == email);

        // Never promote an existing Customer automatically.
        if (existingAdmin is not null)
        {
            if (existingAdmin.Role != "Admin")
            {
                throw new InvalidOperationException(
                    "The configured Admin email already belongs to a non-Admin account.");
            }

            return;
        }

        var admin = new Customer
        {
            FullName = "System Administrator",
            Email = email,
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        admin.PasswordHash = _passwordHasher.HashPassword(
            admin,
            password);

        await _context.Customers.AddAsync(admin);
        await _context.SaveChangesAsync();
    }
}
