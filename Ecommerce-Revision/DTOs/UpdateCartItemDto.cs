
using System.ComponentModel.DataAnnotations;

namespace Ecommerce_Revision.DTOs;

public class UpdateCartItemDto
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
