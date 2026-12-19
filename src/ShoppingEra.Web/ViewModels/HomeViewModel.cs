using ShoppingEra.Web.Models;

namespace ShoppingEra.Web.ViewModels;

public class HomeViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Product> FeaturedProducts { get; set; } = new();
    public List<Product> NewArrivals { get; set; } = new();
    public Dictionary<int, int> CategoryProductCounts { get; set; } = new();
    public int ProductCount { get; set; }
    public double AverageRating { get; set; }
}
