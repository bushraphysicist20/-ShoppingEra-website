using ShoppingEra.Web.Models;

namespace ShoppingEra.Web.Services;

/// <summary>
/// Calculated cart values shared by the cart, checkout and layout views.
/// </summary>
public class CartSummary
{
    public List<CartItem> Items { get; init; } = new();

    public int ItemCount => Items.Sum(i => i.Quantity);

    /// <summary>Subtotal shown in the cart, based on the stored line totals.</summary>
    public decimal Subtotal => Items.Sum(i => i.LineTotal);

    public decimal Shipping => Items.Count == 0
        ? 0m
        : Subtotal >= CartService.FreeShippingThreshold ? 0m : CartService.StandardShipping;

    public decimal Total => Subtotal + Shipping;

    public decimal AmountToFreeShipping => Math.Max(0m, CartService.FreeShippingThreshold - Subtotal);

    public bool QualifiesForFreeShipping => Items.Count > 0 && Subtotal >= CartService.FreeShippingThreshold;
}
