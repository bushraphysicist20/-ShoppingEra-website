using ShoppingEra.Web.Models;

namespace ShoppingEra.Web.ViewModels;

public class ProductsIndexViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public Dictionary<int, int> CategoryCounts { get; set; } = new();

    public string? Query { get; set; }
    public string? CategorySlug { get; set; }
    public string Sort { get; set; } = "featured";

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
    public int TotalCount { get; set; }

    public int TotalPages => TotalCount == 0
        ? 1
        : (int)Math.Ceiling((double)TotalCount / PageSize);

    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;

    public string? ActiveCategoryName => Categories
        .FirstOrDefault(c => c.Slug == CategorySlug)?.Name;
}
