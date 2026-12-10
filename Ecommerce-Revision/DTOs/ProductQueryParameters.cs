
namespace Ecommerce_Revision.DTOs;

public class ProductQueryParameters
{
    public string? SearchTerm { get; set; }

    public int? CategoryId { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public bool? IsActive { get; set; }

    public string SortBy { get; set; } = "ProductName";

    public string SortOrder { get; set; } = "asc";

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
