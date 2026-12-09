
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Services;
using Microsoft.Extensions.Configuration;

namespace Ecommerce_Revision.Tests.Services;

public class TokenServiceTests
{
    private const string TestKey =
        "ThisIsATestSigningKeyWithAtLeast32Bytes123456";

    private static IConfiguration CreateConfiguration(
        string? key = TestKey,
        string? issuer = "Ecommerce-Revision",
        string? audience = "Ecommerce-Revision-Frontend",
        int expiryMinutes = 60)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = key,
            ["Jwt:Issuer"] = issuer,
            ["Jwt:Audience"] = audience,
            ["Jwt:ExpiryMinutes"] = expiryMinutes.ToString()
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }

    [Fact]
    public void GenerateToken_ValidCustomer_CreatesTokenWithExpectedClaims()
    {
        // Arrange
        var service = new TokenService(CreateConfiguration());

        var customer = new Customer
        {
            CustomerId = 10,
            FullName = "Test Customer",
            Email = "customer@test.com",
            Role = "Customer",
            IsActive = true
        };

        // Act
        var tokenString = service.GenerateToken(
            customer,
            out var expiresAt);

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(tokenString);

        // Assert
        Assert.Equal("Ecommerce-Revision", token.Issuer);

        Assert.Contains(
            "Ecommerce-Revision-Frontend",
            token.Audiences);

        Assert.Equal(
            "10",
            token.Claims.First(c =>
                c.Type == ClaimTypes.NameIdentifier).Value);

        Assert.Equal(
            "Test Customer",
            token.Claims.First(c =>
                c.Type == ClaimTypes.Name).Value);

        Assert.Equal(
            "customer@test.com",
            token.Claims.First(c =>
                c.Type == ClaimTypes.Email).Value);

        Assert.Equal(
            "Customer",
            token.Claims.First(c =>
                c.Type == ClaimTypes.Role).Value);

        Assert.True(expiresAt > DateTime.UtcNow);
    }

    [Fact]
    public void GenerateToken_AdminCustomer_IncludesAdminRoleClaim()
    {
        // Arrange
        var service = new TokenService(CreateConfiguration());

        var admin = new Customer
        {
            CustomerId = 99,
            FullName = "Test Admin",
            Email = "admin@test.com",
            Role = "Admin",
            IsActive = true
        };

        // Act
        var tokenString = service.GenerateToken(
            admin,
            out _);

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(tokenString);

        // Assert
        Assert.Equal(
            "Admin",
            token.Claims.First(c =>
                c.Type == ClaimTypes.Role).Value);
    }

    [Fact]
    public void GenerateToken_MissingConfiguration_ThrowsException()
    {
        // Arrange
        var service = new TokenService(CreateConfiguration(key: null));

        var customer = new Customer
        {
            CustomerId = 1,
            FullName = "Test Customer",
            Email = "customer@test.com",
            Role = "Customer"
        };

        // Act and Assert
        var exception = Assert.Throws<InvalidOperationException>(
            () => service.GenerateToken(customer, out _));

        Assert.Equal("JWT configuration is missing.", exception.Message);
    }

    [Fact]
    public void GenerateToken_ShortSigningKey_ThrowsException()
    {
        // Arrange
        var service = new TokenService(
            CreateConfiguration(key: "short-key"));

        var customer = new Customer
        {
            CustomerId = 1,
            FullName = "Test Customer",
            Email = "customer@test.com",
            Role = "Customer"
        };

        // Act and Assert
        var exception = Assert.Throws<InvalidOperationException>(
            () => service.GenerateToken(customer, out _));

        Assert.Equal(
            "JWT signing key must contain at least 32 bytes.",
            exception.Message);
    }
}
