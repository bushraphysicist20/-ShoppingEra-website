using ShoppingEra.Web.Models;

namespace ShoppingEra.Web.ViewModels;

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public List<Product> RelatedProducts { get; set; } = new();
}
