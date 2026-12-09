using amazon.Features.Products.DTOs;
using amazon.Features.Products.Services.interfaceServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace amazon.Features.Products.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // GET: api/Products
    [HttpGet]
    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAllAsync();
        return Ok(products);
    }

    // GET: api/Products/5
    [HttpGet("{productId:int}")]
    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> GetById([FromRoute] int productId)
    {
        var product = await _productService.GetByIdAsync(productId);

        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(product);
    }

    // POST: api/Products
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request)
    {
        try
        {
            var product = await _productService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { productId = product.ProductId },
                product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/Products/5
    [HttpPut("{productId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        [FromRoute] int productId,
        [FromBody] UpdateProductRequest request)
    {
        try
        {
            var product = await _productService.UpdateAsync(productId, request);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            return Ok(product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/Products/5
    [HttpDelete("{productId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        [FromRoute] int productId)
    {
        var deleted = await _productService.DeleteAsync(productId);

        if (!deleted)
            return NotFound(new { message = "Product not found." });

        return Ok(new { message = "Product deleted successfully." });
    }
    
    
// GET: api/Products/search
    [HttpGet("search")]
    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> Search(
        [FromQuery] ProductSearchRequest request)
    {
        try
        {
            var result = await _productService.SearchAsync(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

}