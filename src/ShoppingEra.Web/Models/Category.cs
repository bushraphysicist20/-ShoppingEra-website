using System.ComponentModel.DataAnnotations;

namespace ShoppingEra.Web.Models;

/// <summary>
/// A product category shown on the home page and used for filtering.
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(300)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Bootstrap Icons class, for example "bi-headphones".</summary>
    [StringLength(60)]
    public string Icon { get; set; } = "bi-bag";

    public int SortOrder { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
