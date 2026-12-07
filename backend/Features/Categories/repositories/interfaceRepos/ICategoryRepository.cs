using amazon.Features.Categories.Models;

namespace amazon.Features.Categories.repositories.interfaceRepos;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int categoryId);

    Task<Category> CreateAsync(Category category);

    Task<Category?> UpdateAsync(int categoryId, Category category);

    Task<bool> DeleteAsync(int categoryId);
}