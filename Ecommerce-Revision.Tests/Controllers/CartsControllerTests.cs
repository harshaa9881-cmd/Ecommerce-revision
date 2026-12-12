
using System.Security.Claims;
using Ecommerce_Revision.Controllers;
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Ecommerce_Revision.Tests.Controllers;

public class CartsControllerTests
{
    private static CartsController CreateController(
        Mock<ICartService> cartService,
        int authenticatedCustomerId)
    {
        var controller = new CartsController(cartService.Object);

        var identity = new ClaimsIdentity(
            new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    authenticatedCustomerId.ToString()),
                new Claim(ClaimTypes.Role, "Customer")
            },
            "TestAuthentication");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        return controller;
    }

    [Fact]
    public void Controller_RequiresCustomerRole()
    {
        var attribute = typeof(CartsController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .FirstOrDefault();

        Assert.NotNull(attribute);
        Assert.Equal("Customer", attribute.Roles);
    }

    [Fact]
    public async Task GetCart_WhenCustomerIdDoesNotMatch_ReturnsForbid()
    {
        var service = new Mock<ICartService>();
        var controller = CreateController(service, 10);

        var result = await controller.GetCart(20);

        Assert.IsType<ForbidResult>(result);
        service.Verify(
            x => x.GetCartAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task AddItem_WhenCustomerIdDoesNotMatch_ReturnsForbid()
    {
        var service = new Mock<ICartService>();
        var controller = CreateController(service, 10);

        var result = await controller.AddItem(
            20,
            new AddCartItemDto { ProductId = 1, Quantity = 1 });

        Assert.IsType<ForbidResult>(result);
        service.Verify(
            x => x.AddItemAsync(
                It.IsAny<int>(), It.IsAny<AddCartItemDto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateItem_WhenCustomerIdDoesNotMatch_ReturnsForbid()
    {
        var service = new Mock<ICartService>();
        var controller = CreateController(service, 10);

        var result = await controller.UpdateItem(
            20,
            1,
            new UpdateCartItemDto { Quantity = 2 });

        Assert.IsType<ForbidResult>(result);
        service.Verify(
            x => x.UpdateItemAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<UpdateCartItemDto>()),
            Times.Never);
    }

    [Fact]
    public async Task RemoveItem_WhenCustomerIdDoesNotMatch_ReturnsForbid()
    {
        var service = new Mock<ICartService>();
        var controller = CreateController(service, 10);

        var result = await controller.RemoveItem(20, 1);

        Assert.IsType<ForbidResult>(result);
        service.Verify(
            x => x.RemoveItemAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }
}
