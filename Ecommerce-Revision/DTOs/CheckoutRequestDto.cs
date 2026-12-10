
using System.ComponentModel.DataAnnotations;
using Ecommerce_Revision.Enums;

namespace Ecommerce_Revision.DTOs;

public class CheckoutRequestDto
{
    public bool SimulatePaymentFailure { get; set; }
    [Required, MaxLength(250)]
    public string AddressLine { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string State { get; set; } = string.Empty;

    [Required, MaxLength(15)]
    public string PostalCode { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [EnumDataType(typeof(PaymentMethod))]
    public PaymentMethod PaymentMethod { get; set; }
}
