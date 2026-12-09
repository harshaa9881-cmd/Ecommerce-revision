
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services;
using Ecommerce_Revision.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace Ecommerce_Revision.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<ICustomerRepository> _customerRepositoryMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly IPasswordHasher<Customer> _passwordHasher;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _customerRepositoryMock = new Mock<ICustomerRepository>();
        _tokenServiceMock = new Mock<ITokenService>();
        _passwordHasher = new PasswordHasher<Customer>();

        _tokenServiceMock
            .Setup(t => t.GenerateToken(
                It.IsAny<Customer>(),
                out It.Ref<DateTime>.IsAny))
            .Returns((Customer customer, out DateTime expiresAt) =>
            {
                expiresAt = DateTime.UtcNow.AddHours(1);
                return "test-jwt-token";
            });

        _authService = new AuthService(
            _customerRepositoryMock.Object,
            _passwordHasher,
            _tokenServiceMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_ValidData_CreatesCustomer()
    {
        // Arrange
        var dto = new RegisterRequestDto
        {
            FullName = "Test Customer",
            Email = "  CUSTOMER@TEST.COM  ",
            Password = "Password123",
            PhoneNumber = "9876543210"
        };

        _customerRepositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync((Customer?)null);

        Customer? savedCustomer = null;

        _customerRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Customer>()))
            .Callback<Customer>(customer => savedCustomer = customer)
            .Returns(Task.CompletedTask);

        _customerRepositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _authService.RegisterAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Customer", result.FullName);
        Assert.Equal("customer@test.com", result.Email);
        Assert.Equal("Customer", result.Role);
        Assert.Equal("test-jwt-token", result.Token);

        Assert.NotNull(savedCustomer);
        Assert.Equal("Customer", savedCustomer.Role);
        Assert.True(savedCustomer.IsActive);
        Assert.NotEqual("Password123", savedCustomer.PasswordHash);

        Assert.Equal(
            PasswordVerificationResult.Success,
            _passwordHasher.VerifyHashedPassword(
                savedCustomer,
                savedCustomer.PasswordHash,
                "Password123"));

        _customerRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Customer>()),
            Times.Once);

        _customerRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ReturnsNull()
    {
        // Arrange
        var existingCustomer = new Customer
        {
            CustomerId = 1,
            FullName = "Existing Customer",
            Email = "customer@test.com",
            PasswordHash = "existing-hash",
            Role = "Customer",
            IsActive = true
        };

        _customerRepositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync(existingCustomer);

        var dto = new RegisterRequestDto
        {
            FullName = "Another Customer",
            Email = "customer@test.com",
            Password = "Password123"
        };

        // Act
        var result = await _authService.RegisterAsync(dto);

        // Assert
        Assert.Null(result);

        _customerRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Customer>()),
            Times.Never);

        _customerRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_AlwaysAssignsCustomerRole()
    {
        // Arrange
        _customerRepositoryMock
            .Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((Customer?)null);

        Customer? savedCustomer = null;

        _customerRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Customer>()))
            .Callback<Customer>(customer => savedCustomer = customer)
            .Returns(Task.CompletedTask);

        _customerRepositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        await _authService.RegisterAsync(new RegisterRequestDto
        {
            FullName = "Normal Customer",
            Email = "normal@test.com",
            Password = "Password123"
        });

        // Assert
        Assert.NotNull(savedCustomer);
        Assert.Equal("Customer", savedCustomer.Role);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        var customer = new Customer
        {
            CustomerId = 1,
            FullName = "Test Customer",
            Email = "customer@test.com",
            Role = "Customer",
            IsActive = true
        };

        customer.PasswordHash = _passwordHasher.HashPassword(
            customer,
            "Password123");

        _customerRepositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        // Act
        var result = await _authService.LoginAsync(
            new LoginRequestDto
            {
                Email = " CUSTOMER@TEST.COM ",
                Password = "Password123"
            });

        // Assert
        Assert.NotNull(result);
        Assert.Equal(customer.CustomerId, result.CustomerId);
        Assert.Equal("customer@test.com", result.Email);
        Assert.Equal("Customer", result.Role);
        Assert.Equal("test-jwt-token", result.Token);
    }

    [Fact]
    public async Task LoginAsync_IncorrectPassword_ReturnsNull()
    {
        // Arrange
        var customer = CreateCustomerWithPassword("CorrectPassword123");

        _customerRepositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        // Act
        var result = await _authService.LoginAsync(
            new LoginRequestDto
            {
                Email = "customer@test.com",
                Password = "WrongPassword123"
            });

        // Assert
        Assert.Null(result);

        _tokenServiceMock.Verify(
            t => t.GenerateToken(
                It.IsAny<Customer>(),
                out It.Ref<DateTime>.IsAny),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ReturnsNull()
    {
        // Arrange
        _customerRepositoryMock
            .Setup(r => r.GetByEmailAsync("unknown@test.com"))
            .ReturnsAsync((Customer?)null);

        // Act
        var result = await _authService.LoginAsync(
            new LoginRequestDto
            {
                Email = "unknown@test.com",
                Password = "Password123"
            });

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_InactiveCustomer_ReturnsNull()
    {
        // Arrange
        var customer = CreateCustomerWithPassword(
            "Password123",
            isActive: false);

        _customerRepositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        // Act
        var result = await _authService.LoginAsync(
            new LoginRequestDto
            {
                Email = "customer@test.com",
                Password = "Password123"
            });

        // Assert
        Assert.Null(result);

        _tokenServiceMock.Verify(
            t => t.GenerateToken(
                It.IsAny<Customer>(),
                out It.Ref<DateTime>.IsAny),
            Times.Never);
    }

    private Customer CreateCustomerWithPassword(
        string password,
        bool isActive = true)
    {
        var customer = new Customer
        {
            CustomerId = 1,
            FullName = "Test Customer",
            Email = "customer@test.com",
            Role = "Customer",
            IsActive = isActive
        };

        customer.PasswordHash = _passwordHasher.HashPassword(
            customer,
            password);

        return customer;
    }
}
