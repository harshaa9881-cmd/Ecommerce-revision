using System;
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
            CategoryId = dto.CategoryId,
            IsActive = true,

            Inventory = new Inventory
            {
                QuantityAvailable = dto.StockQuantity,
                LastUpdated = DateTime.UtcNow
            }
        };

        await _productRepository.AddAsync(product);

        return product;
    }

    public async Task<PagedResult<Product>> SearchProductsAsync(
        ProductQueryParameters parameters)
    {
        if (parameters.PageNumber < 1)
            throw new ArgumentException(
                "Page number must be greater than zero.");

        if (parameters.PageSize < 1 || parameters.PageSize > 100)
            throw new ArgumentException(
                "Page size must be between 1 and 100.");

        if (parameters.CategoryId.HasValue &&
            parameters.CategoryId.Value <= 0)
            throw new ArgumentException(
                "Category ID must be greater than zero.");

        if (parameters.MinPrice.HasValue &&
            parameters.MinPrice.Value < 0)
            throw new ArgumentException(
                "Minimum price cannot be negative.");

        if (parameters.MaxPrice.HasValue &&
            parameters.MaxPrice.Value < 0)
            throw new ArgumentException(
                "Maximum price cannot be negative.");

        if (parameters.MinPrice.HasValue &&
            parameters.MaxPrice.HasValue &&
            parameters.MinPrice.Value > parameters.MaxPrice.Value)
            throw new ArgumentException(
                "Minimum price cannot exceed maximum price.");

        string[] allowedSortColumns =
        [
            "ProductName",
        "Price",
        "StockQuantity"
        ];

        if (!allowedSortColumns.Contains(
            parameters.SortBy,
            StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid sort column. Use ProductName, Price or StockQuantity.");
        }

        if (!parameters.SortOrder.Equals(
            "asc",
            StringComparison.OrdinalIgnoreCase) &&
            !parameters.SortOrder.Equals(
            "desc",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Sort order must be asc or desc.");
        }

        var result = await _productRepository.SearchAsync(parameters);

        return new PagedResult<Product>
        {
            Items = result.Items,
            TotalCount = result.TotalCount,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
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
        if (product.Inventory == null)
        {
            throw new InvalidOperationException(
                "Inventory record not found for this product.");
        }

        product.Inventory.QuantityAvailable = dto.StockQuantity;
        product.Inventory.LastUpdated = DateTime.UtcNow;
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
