using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingEra.Web.Data;
using ShoppingEra.Web.ViewModels;

namespace ShoppingEra.Web.Controllers;

public class ProductsController : Controller
{
    private const int PageSize = 9;
    private readonly ApplicationDbContext _db;

    public ProductsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? q, string? category, string sort = "featured", int page = 1)
    {
        var productsQuery = _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            productsQuery = productsQuery.Where(p =>
                EF.Functions.Like(p.Name, $"%{term}%") ||
                EF.Functions.Like(p.ShortDescription, $"%{term}%") ||
                EF.Functions.Like(p.Description, $"%{term}%") ||
                EF.Functions.Like(p.Category!.Name, $"%{term}%"));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            productsQuery = productsQuery.Where(p => p.Category!.Slug == category);
        }

        productsQuery = sort switch
        {
            "price-asc" => productsQuery.OrderBy(p => p.Price),
            "price-desc" => productsQuery.OrderByDescending(p => p.Price),
            "newest" => productsQuery.OrderByDescending(p => p.CreatedAt),
            "rating" => productsQuery.OrderByDescending(p => p.Rating).ThenByDescending(p => p.ReviewCount),
            _ => productsQuery.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.Rating)
        };

        var totalCount = await productsQuery.CountAsync();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling((double)totalCount / PageSize);
        page = Math.Clamp(page, 1, totalPages);

        var products = await productsQuery
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var categories = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        var categoryCounts = await _db.Products
            .AsNoTracking()
            .GroupBy(p => p.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count);

        var model = new ProductsIndexViewModel
        {
            Products = products,
            Categories = categories,
            CategoryCounts = categoryCounts,
            Query = q,
            CategorySlug = category,
            Sort = sort,
            Page = page,
            PageSize = PageSize,
            TotalCount = totalCount
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        var relatedProducts = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id)
            .OrderByDescending(p => p.Rating)
            .Take(4)
            .ToListAsync();

        return View(new ProductDetailsViewModel
        {
            Product = product,
            RelatedProducts = relatedProducts
        });
    }
}
