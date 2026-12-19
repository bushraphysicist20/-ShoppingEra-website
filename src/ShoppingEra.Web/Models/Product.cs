using System.ComponentModel.DataAnnotations;

namespace ShoppingEra.Web.Models;

/// <summary>
/// A product listed in the ShoppingEra catalogue.
/// </summary>
public class Product
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(140)]
    public string Slug { get; set; } = string.Empty;

    [Required, StringLength(220)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    /// <summary>Optional original price. When higher than <see cref="Price"/>, the product is on sale.</summary>
    [Range(0.01, 1000000)]
    public decimal? CompareAtPrice { get; set; }

    [Required, StringLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Range(0, 5)]
    public double Rating { get; set; }

    public int ReviewCount { get; set; }

    [Range(0, 10000)]
    public int Stock { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsNew { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsOnSale => CompareAtPrice.HasValue && CompareAtPrice.Value > Price;

    public int DiscountPercent => IsOnSale
        ? (int)Math.Round((1 - (double)Price / (double)CompareAtPrice!.Value) * 100)
        : 0;

    public bool InStock => Stock > 0;
}
