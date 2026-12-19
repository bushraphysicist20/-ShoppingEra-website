using ShoppingEra.Web.Models;

namespace ShoppingEra.Web.Services;

public record CartOperationResult(bool Success, string Message);

public interface ICartService
{
    Task<List<CartItem>> GetItemsAsync();
    Task<CartSummary> GetSummaryAsync();
    Task<int> GetItemCountAsync();
    Task<CartOperationResult> AddAsync(int productId, int quantity);
    Task<CartOperationResult> UpdateQuantityAsync(int cartItemId, int quantity);
    Task<CartOperationResult> RemoveAsync(int cartItemId);
    Task ClearAsync();
    Task MergeGuestCartAsync(int userId);
}
