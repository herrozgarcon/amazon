using amazon.Data;
using amazon.Features.Products.DTOs;
using amazon.Features.Products.Models;
using amazon.Features.Products.repositories.interfaceRepos;
using Microsoft.EntityFrameworkCore;

namespace amazon.Features.Products.repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int productId)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<Product?> UpdateAsync(Product product)
    {
        var existingProduct = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

        if (existingProduct == null)
            return null;

        existingProduct.CategoryId = product.CategoryId;
        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.ImageUrl = product.ImageUrl;

        await _context.SaveChangesAsync();

        return existingProduct;
    }

    public async Task<bool> DeleteAsync(int productId)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        if (product == null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return true;
    }
    
    
    public async Task<(List<Product> Products, int TotalCount)> SearchAsync(
        ProductSearchRequest request)
    {
        IQueryable<Product> query = _context.Products.AsNoTracking();

        // Keyword search
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.Trim();

            query = query.Where(p =>
                p.Name.Contains(searchTerm) ||
                (p.Description != null &&
                 p.Description.Contains(searchTerm)));
        }

        // Category filtering
        if (request.CategoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == request.CategoryId.Value);
        }

        // Minimum price filtering
        if (request.MinPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price >= request.MinPrice.Value);
        }

        // Maximum price filtering
        if (request.MaxPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price <= request.MaxPrice.Value);
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Sorting
        query = request.SortBy.ToLower() switch
        {
            "price" => request.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(p => p.Price)
                : query.OrderBy(p => p.Price),

            "name" => request.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(p => p.Name)
                : query.OrderBy(p => p.Name),

            _ => query.OrderBy(p => p.Name)
        };

        // Pagination
        var products = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return (products, totalCount);
    }

}