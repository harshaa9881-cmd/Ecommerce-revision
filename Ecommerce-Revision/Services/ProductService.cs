
using Ecommerce_Revision.DTOs;
using Ecommerce_Revision.Models;
using Ecommerce_Revision.Repositories.Interfaces;
using Ecommerce_Revision.Services.Interfaces;

namespace Ecommerce_Revision.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await _productRepository.GetByIdAsync(id);
    }

    public async Task<Product> CreateProductAsync(ProductCreateDto dto)
    {
        string productName = dto.ProductName.Trim();

        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name is required.");

        if (dto.Price <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        if (dto.StockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative.");

        bool categoryExists =
            await _productRepository.CategoryExistsAsync(dto.CategoryId);

        if (!categoryExists)
            throw new InvalidOperationException(
                "Selected category does not exist or is inactive.");

        var product = new Product
        {
            ProductName = productName,
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId,
            IsActive = true
        };

        await _productRepository.AddAsync(product);

        return product;
    }

    public async Task<bool> UpdateProductAsync(int id, ProductUpdateDto dto)
    {
        if (id <= 0)
            return false;

        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return false;

        string productName = dto.ProductName.Trim();

        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name is required.");

        if (dto.Price <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        if (dto.StockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative.");

        bool categoryExists =
            await _productRepository.CategoryExistsAsync(dto.CategoryId);

        if (!categoryExists)
            throw new InvalidOperationException(
                "Selected category does not exist or is inactive.");

        product.ProductName = productName;
        product.Description = dto.Description?.Trim();
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;

        await _productRepository.UpdateAsync(product);

        return true;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        if (id <= 0)
            return false;

        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return false;

        bool hasRelatedRecords =
            await _productRepository.HasRelatedRecordsAsync(id);

        if (hasRelatedRecords)
        {
            throw new InvalidOperationException(
                "Cannot delete a product referenced by a cart or order. Deactivate it instead.");
        }

        await _productRepository.DeleteAsync(product);

        return true;
    }
}
