using amazon.Features.Categories.repositories.interfaceRepos;
using amazon.Features.Products.DTOs;
using amazon.Features.Products.Models;
using amazon.Features.Products.repositories.interfaceRepos;
using amazon.Features.Products.Services.interfaceServices;

namespace amazon.Features.Products.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<List<ProductResponse>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    public async Task<ProductResponse?> GetByIdAsync(int productId)
    {
        var product = await _productRepository.GetByIdAsync(productId);

        return product == null ? null : MapToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

        if (category == null)
            throw new ArgumentException("The selected category does not exist.");

        ValidateProduct(request.Name, request.Price, request.StockQuantity);

        var product = new Product
        {
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            ImageUrl = request.ImageUrl
        };

        var createdProduct = await _productRepository.CreateAsync(product);

        return MapToResponse(createdProduct);
    }

    public async Task<ProductResponse?> UpdateAsync(
        int productId,
        UpdateProductRequest request)
    {
        var existingProduct = await _productRepository.GetByIdAsync(productId);

        if (existingProduct == null)
            return null;

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

        if (category == null)
            throw new ArgumentException("The selected category does not exist.");

        ValidateProduct(request.Name, request.Price, request.StockQuantity);

        existingProduct.CategoryId = request.CategoryId;
        existingProduct.Name = request.Name.Trim();
        existingProduct.Description = request.Description;
        existingProduct.Price = request.Price;
        existingProduct.StockQuantity = request.StockQuantity;
        existingProduct.ImageUrl = request.ImageUrl;

        var updatedProduct = await _productRepository.UpdateAsync(existingProduct);

        return updatedProduct == null ? null : MapToResponse(updatedProduct);
    }

    public async Task<bool> DeleteAsync(int productId)
    {
        return await _productRepository.DeleteAsync(productId);
    }

    private static void ValidateProduct(string name, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        if (stockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative.");
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            ProductId = product.ProductId,
            CategoryId = product.CategoryId,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl
        };
    }
}