using amazon.Data;
using amazon.Features.Categories.Models;
using amazon.Features.Categories.repositories.interfaceRepos;
using Microsoft.EntityFrameworkCore;

namespace amazon.Features.Categories.repositories;

public class CategoryRepository:ICategoryRepository
{
    private readonly AppDbContext _context;
    
    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    //get all categories 
    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories.AsNoTracking().ToListAsync();
    }
    
    //get by id 
    public async Task<Category?> GetByIdAsync(int categoryId)
    {
        return await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);
    }

    //create an category 
    public async Task<Category> CreateAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        return category;
    }
    
    //update category 
    public async Task<Category?> UpdateAsync(
        int categoryId,
        Category category)
    {
        var existingCategory = await _context.Categories
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

        if (existingCategory == null)
            return null;

        existingCategory.Name = category.Name;
        existingCategory.Description = category.Description;

        await _context.SaveChangesAsync();

        return existingCategory;
    }

    
    //delete category 
    public async Task<bool> DeleteAsync(int categoryId)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

        if (category == null)
            return false;

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return true;
    }

    
    
}