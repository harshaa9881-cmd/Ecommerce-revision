using Ecommerce_Revision.Data;
using Ecommerce_Revision.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Revision.Tests.Data
{
    public class ApplicationDbContextTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(
                    Guid.NewGuid().ToString()
                )
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CanAddAndRetrieveCategory()
        {
            // Arrange
            using var context = CreateContext();

            var category = new Category
            {
                CategoryName = "Electronics"
            };

            // Act
            context.Categories.Add(category);

            await context.SaveChangesAsync();

            var result = await context.Categories
                .FirstOrDefaultAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Electronics", result.CategoryName);
        }

        [Fact]
        public void DbContext_ContainsExpectedDbSets()
        {
            // Arrange
            using var context = CreateContext();

            // Assert
            Assert.NotNull(context.Customers);
            Assert.NotNull(context.Addresses);
            Assert.NotNull(context.Categories);
            Assert.NotNull(context.Products);
            Assert.NotNull(context.Carts);
            Assert.NotNull(context.CartItems);
            Assert.NotNull(context.Orders);
            Assert.NotNull(context.OrderItems);
            Assert.NotNull(context.Payments);
            Assert.NotNull(context.Shipments);
        }
    }
}