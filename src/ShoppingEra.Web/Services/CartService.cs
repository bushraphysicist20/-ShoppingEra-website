using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ShoppingEra.Web.Data;
using ShoppingEra.Web.Models;

namespace ShoppingEra.Web.Services;

/// <summary>
/// Manages carts for both signed-in customers and guests. A signed-in cart is keyed
/// by user id; a guest cart is keyed by a long-lived, HTTP-only cookie.
/// </summary>
public sealed class CartService : ICartService
{
    public const decimal FreeShippingThreshold = 75.00m;
    public const decimal StandardShipping = 6.99m;
    public const int MaxQuantityPerItem = 10;

    private const string CartCookieName = "ShoppingEra.CartId";
    private const string CartKeyCacheName = "ShoppingEra.CartKey";

    private readonly ApplicationDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(ApplicationDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<CartItem>> GetItemsAsync()
    {
        var key = GetCartKey();
        return await _db.CartItems
            .Include(i => i.Product)
            .Where(i => i.CartKey == key)
            .OrderBy(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<CartSummary> GetSummaryAsync()
    {
        var items = await GetItemsAsync();
        return new CartSummary { Items = items };
    }

    public async Task<int> GetItemCountAsync()
    {
        var key = GetCartKey();
        return await _db.CartItems
            .Where(i => i.CartKey == key)
            .SumAsync(i => (int?)i.Quantity) ?? 0;
    }

    public async Task<CartOperationResult> AddAsync(int productId, int quantity)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (product is null)
        {
            return new CartOperationResult(false, "That product could not be found.");
        }

        if (product.Stock <= 0)
        {
            return new CartOperationResult(false, "This product is currently out of stock.");
        }

        var maxAllowed = Math.Min(product.Stock, MaxQuantityPerItem);
        var requested = Math.Clamp(quantity, 1, maxAllowed);
        var key = GetCartKey();

        var existing = await _db.CartItems
            .FirstOrDefaultAsync(i => i.CartKey == key && i.ProductId == productId);

        if (existing is not null)
        {
            var newQuantity = Math.Min(existing.Quantity + requested, maxAllowed);
            if (newQuantity == existing.Quantity)
            {
                return new CartOperationResult(false,
                    $"You already have the maximum available quantity of {product.Name} in your cart.");
            }

            existing.Quantity = newQuantity;
            existing.LineTotal = newQuantity * product.Price;
            existing.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return new CartOperationResult(true, $"{product.Name} was added to your cart.");
        }

        _db.CartItems.Add(new CartItem
        {
            CartKey = key,
            ProductId = product.Id,
            Quantity = requested,
            LineTotal = requested * product.Price,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return new CartOperationResult(true, $"{product.Name} was added to your cart.");
    }

    public async Task<CartOperationResult> UpdateQuantityAsync(int cartItemId, int quantity)
    {
        var key = GetCartKey();
        var item = await _db.CartItems
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == cartItemId && i.CartKey == key);

        if (item is null || item.Product is null)
        {
            return new CartOperationResult(false, "That cart item could not be found.");
        }

        if (quantity < 1)
        {
            return new CartOperationResult(false, "Quantity must be at least 1. Use remove to delete an item.");
        }

        var maxAllowed = Math.Min(item.Product.Stock, MaxQuantityPerItem);
        if (quantity > maxAllowed)
        {
            return new CartOperationResult(false,
                $"Only {maxAllowed} unit(s) of {item.Product.Name} are available.");
        }

        if (quantity < item.Quantity)
        {
            item.LineTotal = quantity * item.Product.Price;
        }

        item.Quantity = quantity;
        item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new CartOperationResult(true, "Cart updated.");
    }

    public async Task<CartOperationResult> RemoveAsync(int cartItemId)
    {
        var key = GetCartKey();
        var item = await _db.CartItems
            .FirstOrDefaultAsync(i => i.Id == cartItemId && i.CartKey == key);

        if (item is null)
        {
            return new CartOperationResult(false, "That cart item could not be found.");
        }

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return new CartOperationResult(true, "Item removed from your cart.");
    }

    public async Task ClearAsync()
    {
        var key = GetCartKey();
        var items = await _db.CartItems.Where(i => i.CartKey == key).ToListAsync();
        if (items.Count > 0)
        {
            _db.CartItems.RemoveRange(items);
            await _db.SaveChangesAsync();
        }
    }

    public async Task MergeGuestCartAsync(int userId)
    {
        var guestKey = ReadGuestCartKey();
        if (guestKey is null)
        {
            return;
        }

        var guestItems = await _db.CartItems
            .Include(i => i.Product)
            .Where(i => i.CartKey == guestKey)
            .ToListAsync();

        if (guestItems.Count == 0)
        {
            return;
        }

        var userKey = GetUserCartKey(userId);
        foreach (var guestItem in guestItems)
        {
            if (guestItem.Product is null)
            {
                _db.CartItems.Remove(guestItem);
                continue;
            }

            var existing = await _db.CartItems
                .FirstOrDefaultAsync(i => i.CartKey == userKey && i.ProductId == guestItem.ProductId);

            if (existing is null)
            {
                guestItem.CartKey = userKey;
                guestItem.LineTotal = guestItem.Quantity * guestItem.Product.Price;
                guestItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var maxAllowed = Math.Min(guestItem.Product.Stock, MaxQuantityPerItem);
                existing.Quantity = Math.Min(existing.Quantity + guestItem.Quantity, maxAllowed);
                existing.LineTotal = existing.Quantity * guestItem.Product.Price;
                existing.UpdatedAt = DateTime.UtcNow;
                _db.CartItems.Remove(guestItem);
            }
        }

        await _db.SaveChangesAsync();
    }

    private string GetCartKey()
    {
        var context = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("CartService requires an active HTTP context.");

        if (context.Items.TryGetValue(CartKeyCacheName, out var cached) && cached is string cachedKey)
        {
            return cachedKey;
        }

        string key;
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var idValue = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idValue, out var userId))
            {
                key = GetUserCartKey(userId);
                context.Items[CartKeyCacheName] = key;
                return key;
            }
        }

        var existingGuestKey = context.Request.Cookies[CartCookieName];
        if (!string.IsNullOrWhiteSpace(existingGuestKey) && Guid.TryParse(existingGuestKey, out _))
        {
            key = $"guest:{existingGuestKey}";
        }
        else
        {
            var newKey = Guid.NewGuid().ToString("N");
            context.Response.Cookies.Append(CartCookieName, newKey, new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = context.Request.IsHttps,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });
            key = $"guest:{newKey}";
        }

        context.Items[CartKeyCacheName] = key;
        return key;
    }

    private string? ReadGuestCartKey()
    {
        var context = _httpContextAccessor.HttpContext;
        var value = context?.Request.Cookies[CartCookieName];
        return !string.IsNullOrWhiteSpace(value) && Guid.TryParse(value, out _)
            ? $"guest:{value}"
            : null;
    }

    private static string GetUserCartKey(int userId) => $"user:{userId}";
}
