using Ecommerce_Revision.Enums;

namespace Ecommerce_Revision.Models;

public class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    // Navigation property
    public Order Order { get; set; } = null!;
}