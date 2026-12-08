
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;

namespace Ecommerce_Revision.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllProductsAsync();

    Task<Product?> GetProductByIdAsync(int id);

    Task<Product> CreateProductAsync(ProductCreateDto dto);

    Task<bool> UpdateProductAsync(int id, ProductUpdateDto dto);

    Task<bool> DeleteProductAsync(int id);
}
