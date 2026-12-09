namespace amazon.Features.Products.DTOs;

public class ProductPagedResponse
{
    public List<ProductResponse> Products { get; set; } = new();

    public int TotalCount { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalPages { get; set; }

    public bool HasPreviousPage { get; set; }

    public bool HasNextPage { get; set; }
}