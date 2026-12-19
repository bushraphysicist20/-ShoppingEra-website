using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingEra.Web.Data;
using ShoppingEra.Web.Models;
using ShoppingEra.Web.ViewModels;

namespace ShoppingEra.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        var featuredProducts = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsFeatured)
            .OrderByDescending(p => p.Rating)
            .ThenByDescending(p => p.ReviewCount)
            .Take(8)
            .ToListAsync();

        var newArrivals = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsNew)
            .OrderByDescending(p => p.CreatedAt)
            .Take(4)
            .ToListAsync();

        var categoryCounts = await _db.Products
            .AsNoTracking()
            .GroupBy(p => p.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count);

        var model = new HomeViewModel
        {
            Categories = categories,
            FeaturedProducts = featuredProducts,
            NewArrivals = newArrivals,
            CategoryProductCounts = categoryCounts,
            ProductCount = await _db.Products.CountAsync(),
            AverageRating = await _db.Products.AnyAsync()
                ? Math.Round(await _db.Products.AverageAsync(p => p.Rating), 1)
                : 0
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [Route("Home/StatusCode/{code:int}")]
    public new IActionResult StatusCode(int code)
    {
        Response.StatusCode = code;
        ViewData["StatusCode"] = code;
        return View();
    }
}
