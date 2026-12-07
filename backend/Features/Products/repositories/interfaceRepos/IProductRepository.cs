using amazon.Features.Products.Models;

namespace amazon.Features.Products.repositories.interfaceRepos;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int productId);

    Task<Product> CreateAsync(Product product);

    Task<Product?> UpdateAsync(Product product);

    Task<bool> DeleteAsync(int productId);
}