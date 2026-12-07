namespace Ecommerce_Revision.Models;

public class Address
{
    public int AddressId { get; set; }

    public int CustomerId { get; set; }

    public string AddressLine { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string PostalCode { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    // Navigation properties
    public Customer Customer { get; set; } = null!;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}