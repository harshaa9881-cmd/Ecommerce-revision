
namespace Ecommerce_Revision.Models;

public class Inventory
{
    // Also acts as the primary key and foreign key to Product.
    public int ProductId { get; set; }

    // Available stock maintained by the inventory module.
    public int QuantityAvailable { get; set; }

    public DateTime LastUpdated { get; set; }

    // Navigation property
    public Product Product { get; set; } = null!;
}
