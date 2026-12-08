using amazon.Features.Categories.DTOs;
using amazon.Features.Categories.Services.interfaceServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace amazon.Features.Categories.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAllAsync();
        return Ok(categories);
    }

    [HttpGet("{categoryId:int}")]
    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> GetById(int categoryId)
    {
        var category = await _categoryService.GetByIdAsync(categoryId);

        if (category == null)
            return NotFound(new { message = "Category not found." });

        return Ok(category);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryRequest request)
    {
        try
        {
            var category = await _categoryService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { categoryId = category.CategoryId },
                category
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{categoryId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        int categoryId,
        [FromBody] UpdateCategoryRequest request)
    {
        try
        {
            var category = await _categoryService.UpdateAsync(
                categoryId, request);

            if (category == null)
                return NotFound(new { message = "Category not found." });

            return Ok(category);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{categoryId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int categoryId)
    {
        try
        {
            var deleted = await _categoryService.DeleteAsync(categoryId);

            if (!deleted)
                return NotFound(new { message = "Category not found." });

            return Ok(new { message = "Category deleted successfully." });
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            return Conflict(new
            {
                message = "Cannot delete this category because products are associated with it."
            });
        }
    }
}