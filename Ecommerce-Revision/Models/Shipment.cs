using Ecommerce_Revision.Enums;

namespace Ecommerce_Revision.Models;

public class Shipment
{
    public int ShipmentId { get; set; }

    public int OrderId { get; set; }

    public string? TrackingNumber { get; set; }

    public ShipmentStatus ShipmentStatus { get; set; } = ShipmentStatus.Pending;

    public DateTime? ShippedDate { get; set; }

    // Navigation property
    public Order Order { get; set; } = null!;
}