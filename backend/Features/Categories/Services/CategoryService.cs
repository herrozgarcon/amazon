using amazon.Features.Categories.DTOs;
using amazon.Features.Categories.Models;
using amazon.Features.Categories.repositories.interfaceRepos;
using amazon.Features.Categories.Services.interfaceServices;

namespace amazon.Features.Categories.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryResponse>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return categories.Select(category => new CategoryResponse
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description
        }).ToList();
    }

    public async Task<CategoryResponse?> GetByIdAsync(int categoryId)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId);

        if (category == null)
            return null;

        return MapToResponse(category);
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Category name is required.");

        var category = new Category
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        var createdCategory = await _categoryRepository.CreateAsync(category);

        return MapToResponse(createdCategory);
    }

    public async Task<CategoryResponse?> UpdateAsync(
        int categoryId,
        UpdateCategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Category name is required.");

        var category = new Category
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        var updatedCategory = await _categoryRepository.UpdateAsync(
            categoryId,
            category
        );

        if (updatedCategory == null)
            return null;

        return MapToResponse(updatedCategory);
    }

    public async Task<bool> DeleteAsync(int categoryId)
    {
        return await _categoryRepository.DeleteAsync(categoryId);
    }

    private static CategoryResponse MapToResponse(Category category)
    {
        return new CategoryResponse
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description
        };
    }
}