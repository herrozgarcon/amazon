namespace amazon.Features.Categories.DTOs;

public class CategoryResponse
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}