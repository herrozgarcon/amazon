using amazon.Features.Products.DTOs;

namespace amazon.Features.Products.Services.interfaceServices;

public interface IProductService
{
    Task<List<ProductResponse>> GetAllAsync();

    Task<ProductResponse?> GetByIdAsync(int productId);

    Task<ProductResponse> CreateAsync(CreateProductRequest request);

    Task<ProductResponse?> UpdateAsync(
        int productId,
        UpdateProductRequest request);

    Task<bool> DeleteAsync(int productId);
    
    Task<ProductPagedResponse> SearchAsync(ProductSearchRequest request);
}