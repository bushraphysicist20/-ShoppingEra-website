using System.ComponentModel.DataAnnotations;

namespace ShoppingEra.Web.Models;

/// <summary>
/// A line in a cart. Carts are keyed by signed-in user or by a guest cookie.
/// </summary>
public class CartItem
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string CartKey { get; set; } = string.Empty;

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Range(1, 10)]
    public int Quantity { get; set; }

    /// <summary>
    /// Cached line total used by the cart summary. Kept alongside quantity so the
    /// cart can be rendered without recalculating every row.
    /// </summary>
    public decimal LineTotal { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
