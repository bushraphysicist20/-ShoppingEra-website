using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingEra.Web.Data;
using ShoppingEra.Web.Models;

namespace ShoppingEra.Web.ViewComponents;

/// <summary>
/// Renders the category menu in the header and footer. Results are cached for the
/// duration of a single request so the menu is only queried once.
/// </summary>
public class CategoryNavViewComponent : ViewComponent
{
    private const string CacheKey = "ShoppingEra.NavCategories";
    private readonly ApplicationDbContext _db;

    public CategoryNavViewComponent(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync(string viewName = "Default")
    {
        if (HttpContext.Items[CacheKey] is not List<Category> categories)
        {
            categories = await _db.Categories
                .AsNoTracking()
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            HttpContext.Items[CacheKey] = categories;
        }

        return View(viewName, categories);
    }
}
