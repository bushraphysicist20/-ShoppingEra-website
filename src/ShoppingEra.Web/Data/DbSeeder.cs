using Microsoft.EntityFrameworkCore;
using ShoppingEra.Web.Models;
using ShoppingEra.Web.Services;

namespace ShoppingEra.Web.Data;

/// <summary>
/// Creates the SQLite database and fills it with sample catalogue data.
/// The seeder is safe to run on every application start.
/// </summary>
public static class DbSeeder
{
    public const string DemoEmail = "demo@shoppingera.com";
    public const string DemoPassword = "Demo@123";

    public static async Task SeedAsync(ApplicationDbContext db, IPasswordHasher passwordHasher)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Audio", Slug = "audio", Icon = "bi-headphones", SortOrder = 1, Description = "Immersive sound for every moment." },
                new Category { Name = "Wearables", Slug = "wearables", Icon = "bi-smartwatch", SortOrder = 2, Description = "Timepieces that keep pace with you." },
                new Category { Name = "Footwear", Slug = "footwear", Icon = "bi-lightning-charge", SortOrder = 3, Description = "Comfort engineered for the everyday." },
                new Category { Name = "Bags", Slug = "bags", Icon = "bi-bag", SortOrder = 4, Description = "Carry essentials with quiet confidence." },
                new Category { Name = "Home & Living", Slug = "home-living", Icon = "bi-house-heart", SortOrder = 5, Description = "Thoughtful objects for calmer spaces." },
                new Category { Name = "Accessories", Slug = "accessories", Icon = "bi-gem", SortOrder = 6, Description = "The finishing details that matter." });

            await db.SaveChangesAsync();
        }

        if (!await db.Products.AnyAsync())
        {
            var categories = await db.Categories.ToDictionaryAsync(c => c.Slug);
            var products = new List<Product>
            {
                new()
                {
                    Name = "Aurora Wireless Headphones",
                    Slug = "aurora-wireless-headphones",
                    CategoryId = categories["audio"].Id,
                    Price = 189.00m,
                    CompareAtPrice = 249.00m,
                    ImageUrl = "/images/products/aurora-headphones.jpg",
                    Rating = 4.8,
                    ReviewCount = 342,
                    Stock = 24,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    ShortDescription = "Adaptive noise cancellation. 40-hour battery.",
                    Description = "Studio-grade over-ear headphones with adaptive noise cancellation, plush memory-foam cushions and a 40-hour battery. Tune the world out, or let it back in with one tap of transparency mode."
                },
                new()
                {
                    Name = "Pulse Mini Bluetooth Speaker",
                    Slug = "pulse-mini-bluetooth-speaker",
                    CategoryId = categories["audio"].Id,
                    Price = 79.00m,
                    CompareAtPrice = 99.00m,
                    ImageUrl = "/images/products/pulse-speaker.jpg",
                    Rating = 4.6,
                    ReviewCount = 218,
                    Stock = 40,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-24),
                    ShortDescription = "Pocket-sized sound with a 12-hour charge.",
                    Description = "Small enough to slip into a bag, loud enough to fill a room. The Pulse Mini is water-resistant, pairs in seconds and keeps going for up to 12 hours on a single charge."
                },
                new()
                {
                    Name = "EchoBuds Pro",
                    Slug = "echobuds-pro",
                    CategoryId = categories["audio"].Id,
                    Price = 129.00m,
                    ImageUrl = "/images/products/echobuds-pro.jpg",
                    Rating = 4.7,
                    ReviewCount = 189,
                    Stock = 35,
                    IsNew = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-6),
                    ShortDescription = "True wireless earbuds with spatial audio.",
                    Description = "Immersive spatial audio, clear call quality and a compact charging case that adds another 24 hours of listening. Six microphones keep your voice crisp, even on a busy street."
                },
                new()
                {
                    Name = "Nova Smartwatch Series 5",
                    Slug = "nova-smartwatch-series-5",
                    CategoryId = categories["wearables"].Id,
                    Price = 229.00m,
                    CompareAtPrice = 279.00m,
                    ImageUrl = "/images/products/nova-smartwatch.jpg",
                    Rating = 4.7,
                    ReviewCount = 276,
                    Stock = 18,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    ShortDescription = "Health, fitness and notifications on your wrist.",
                    Description = "A bright always-on display, week-long battery life and thoughtful health tracking. Nova Series 5 keeps your day moving without asking for your attention."
                },
                new()
                {
                    Name = "Heritage Leather Watch",
                    Slug = "heritage-leather-watch",
                    CategoryId = categories["wearables"].Id,
                    Price = 149.00m,
                    ImageUrl = "/images/products/heritage-watch.jpg",
                    Rating = 4.9,
                    ReviewCount = 96,
                    Stock = 12,
                    CreatedAt = DateTime.UtcNow.AddDays(-42),
                    ShortDescription = "Classic automatic movement, modern restraint.",
                    Description = "A clean dial, a brushed steel case and a soft Italian leather strap. The Heritage is an automatic watch made to be worn every day and passed down quietly."
                },
                new()
                {
                    Name = "Cloudstep Running Sneakers",
                    Slug = "cloudstep-running-sneakers",
                    CategoryId = categories["footwear"].Id,
                    Price = 119.00m,
                    CompareAtPrice = 149.00m,
                    ImageUrl = "/images/products/cloudstep-sneakers.jpg",
                    Rating = 4.8,
                    ReviewCount = 523,
                    Stock = 30,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-18),
                    ShortDescription = "Responsive cushioning for daily miles.",
                    Description = "A lightweight knit upper and a responsive foam midsole make the Cloudstep feel effortless from the first kilometre. Designed for road runs, long walks and everything between."
                },
                new()
                {
                    Name = "Urban Trail Low Sneakers",
                    Slug = "urban-trail-low-sneakers",
                    CategoryId = categories["footwear"].Id,
                    Price = 94.00m,
                    ImageUrl = "/images/products/urban-trail-sneakers.jpg",
                    Rating = 4.6,
                    ReviewCount = 167,
                    Stock = 22,
                    IsNew = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-8),
                    ShortDescription = "Everyday sneakers with trail-ready grip.",
                    Description = "A low-profile sneaker with a grippy outsole and a durable suede overlay. At home on city pavements, park paths and the occasional shortcut through the woods."
                },
                new()
                {
                    Name = "Atlas Everyday Backpack",
                    Slug = "atlas-everyday-backpack",
                    CategoryId = categories["bags"].Id,
                    Price = 89.00m,
                    CompareAtPrice = 110.00m,
                    ImageUrl = "/images/products/atlas-backpack.jpg",
                    Rating = 4.8,
                    ReviewCount = 301,
                    Stock = 28,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-26),
                    ShortDescription = "A 22L pack built for the daily commute.",
                    Description = "Padded laptop sleeve, weather-resistant shell and a thoughtfully organised interior. The Atlas carries a full workday comfortably, then disappears onto your back."
                },
                new()
                {
                    Name = "Weekender Canvas Tote",
                    Slug = "weekender-canvas-tote",
                    CategoryId = categories["bags"].Id,
                    Price = 64.00m,
                    ImageUrl = "/images/products/weekender-tote.jpg",
                    Rating = 4.5,
                    ReviewCount = 142,
                    Stock = 33,
                    CreatedAt = DateTime.UtcNow.AddDays(-35),
                    ShortDescription = "Heavyweight canvas, room for everything.",
                    Description = "A generous, structured tote in heavyweight cotton canvas with a reinforced base. It holds a laptop, a water bottle and a change of clothes without losing its shape."
                },
                new()
                {
                    Name = "Halo Desk Lamp",
                    Slug = "halo-desk-lamp",
                    CategoryId = categories["home-living"].Id,
                    Price = 69.00m,
                    CompareAtPrice = 85.00m,
                    ImageUrl = "/images/products/halo-desk-lamp.jpg",
                    Rating = 4.7,
                    ReviewCount = 88,
                    Stock = 20,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-22),
                    ShortDescription = "Warm, dimmable light with a small footprint.",
                    Description = "A sculptural desk lamp with three warmth settings and smooth dimming. The Halo casts a soft, focused pool of light for late-night reading or early-morning planning."
                },
                new()
                {
                    Name = "Luna Lounge Chair",
                    Slug = "luna-lounge-chair",
                    CategoryId = categories["home-living"].Id,
                    Price = 349.00m,
                    ImageUrl = "/images/products/luna-lounge-chair.jpg",
                    Rating = 4.9,
                    ReviewCount = 54,
                    Stock = 8,
                    CreatedAt = DateTime.UtcNow.AddDays(-50),
                    ShortDescription = "A quiet corner, elevated.",
                    Description = "A low-slung lounge chair with a solid oak frame and a deep, supportive seat. Designed for the corner of a room where the light is good and the afternoon is slow."
                },
                new()
                {
                    Name = "Terra Ceramic Planter",
                    Slug = "terra-ceramic-planter",
                    CategoryId = categories["home-living"].Id,
                    Price = 39.00m,
                    ImageUrl = "/images/products/terra-planter.jpg",
                    Rating = 4.4,
                    ReviewCount = 121,
                    Stock = 60,
                    IsNew = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    ShortDescription = "Hand-finished stoneware with a drainage tray.",
                    Description = "A softly textured stoneware planter in a warm, earthy glaze. Each piece is finished by hand, so subtle variations in colour are part of the character."
                },
                new()
                {
                    Name = "Brewline Pour-Over Set",
                    Slug = "brewline-pour-over-set",
                    CategoryId = categories["home-living"].Id,
                    Price = 54.00m,
                    ImageUrl = "/images/products/brewline-pour-over.jpg",
                    Rating = 4.8,
                    ReviewCount = 203,
                    Stock = 25,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-28),
                    ShortDescription = "A slower, better morning ritual.",
                    Description = "A glass carafe, a ceramic dripper and a reusable stainless filter. The Brewline set makes a clean, bright cup and looks good doing it."
                },
                new()
                {
                    Name = "Solstice Polarized Sunglasses",
                    Slug = "solstice-polarized-sunglasses",
                    CategoryId = categories["accessories"].Id,
                    Price = 99.00m,
                    CompareAtPrice = 129.00m,
                    ImageUrl = "/images/products/solstice-sunglasses.jpg",
                    Rating = 4.6,
                    ReviewCount = 231,
                    Stock = 26,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-16),
                    ShortDescription = "Lightweight acetate frames, full UV protection.",
                    Description = "Classic proportions with a modern finish. Polarized lenses cut glare, while the hand-polished acetate frame stays comfortable through long, bright days."
                },
                new()
                {
                    Name = "Noir Eau de Parfum",
                    Slug = "noir-eau-de-parfum",
                    CategoryId = categories["accessories"].Id,
                    Price = 85.00m,
                    ImageUrl = "/images/products/noir-parfum.jpg",
                    Rating = 4.9,
                    ReviewCount = 312,
                    Stock = 19,
                    CreatedAt = DateTime.UtcNow.AddDays(-38),
                    ShortDescription = "Amber, cedar and a trace of smoke.",
                    Description = "A warm, grounded fragrance built around amber and cedar with a subtle smoky finish. Noir is understated at first and unmistakable by the end of the evening."
                },
                new()
                {
                    Name = "Voyager Mirrorless Camera",
                    Slug = "voyager-mirrorless-camera",
                    CategoryId = categories["accessories"].Id,
                    Price = 749.00m,
                    CompareAtPrice = 899.00m,
                    ImageUrl = "/images/products/voyager-camera.jpg",
                    Rating = 4.8,
                    ReviewCount = 77,
                    Stock = 6,
                    IsNew = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-4),
                    ShortDescription = "A compact body for everyday storytelling.",
                    Description = "A 24MP mirrorless camera with fast autofocus, in-body stabilisation and a compact body that goes everywhere. Includes a 15-45mm kit lens and a spare battery."
                }
            };

            db.Products.AddRange(products);
            await db.SaveChangesAsync();
        }

        var demoUser = await db.Users.FirstOrDefaultAsync(u => u.Email == DemoEmail);
        if (demoUser is null)
        {
            var hash = passwordHasher.Hash(DemoPassword, out var salt);
            demoUser = new User
            {
                FullName = "Alex Morgan",
                Email = DemoEmail,
                Phone = "+1 555 014 2200",
                PasswordHash = hash,
                PasswordSalt = salt,
                CreatedAt = DateTime.UtcNow.AddDays(-90)
            };
            db.Users.Add(demoUser);
            await db.SaveChangesAsync();
        }

        if (!await db.Orders.AnyAsync(o => o.UserId == demoUser.Id))
        {
            var products = await db.Products.ToDictionaryAsync(p => p.Slug);
            var delivered = new Order
            {
                UserId = demoUser.Id,
                OrderNumber = "SE-2026-1042",
                FullName = demoUser.FullName,
                Email = demoUser.Email,
                Phone = demoUser.Phone ?? string.Empty,
                AddressLine1 = "18 Maple Street",
                AddressLine2 = "Apt 4B",
                City = "Portland",
                State = "Oregon",
                PostalCode = "97205",
                Country = "United States",
                Status = "Delivered",
                CreatedAt = DateTime.UtcNow.AddDays(-14),
                Subtotal = 268.00m,
                Shipping = 0m,
                Total = 268.00m
            };
            delivered.Items.Add(new OrderItem
            {
                ProductId = products["aurora-wireless-headphones"].Id,
                ProductName = products["aurora-wireless-headphones"].Name,
                ImageUrl = products["aurora-wireless-headphones"].ImageUrl,
                UnitPrice = 189.00m,
                Quantity = 1,
                LineTotal = 189.00m
            });
            delivered.Items.Add(new OrderItem
            {
                ProductId = products["pulse-mini-bluetooth-speaker"].Id,
                ProductName = products["pulse-mini-bluetooth-speaker"].Name,
                ImageUrl = products["pulse-mini-bluetooth-speaker"].ImageUrl,
                UnitPrice = 79.00m,
                Quantity = 1,
                LineTotal = 79.00m
            });

            var processing = new Order
            {
                UserId = demoUser.Id,
                OrderNumber = "SE-2026-1078",
                FullName = demoUser.FullName,
                Email = demoUser.Email,
                Phone = demoUser.Phone ?? string.Empty,
                AddressLine1 = "18 Maple Street",
                AddressLine2 = "Apt 4B",
                City = "Portland",
                State = "Oregon",
                PostalCode = "97205",
                Country = "United States",
                Status = "Processing",
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                Subtotal = 39.00m,
                Shipping = 6.99m,
                Total = 45.99m
            };
            processing.Items.Add(new OrderItem
            {
                ProductId = products["terra-ceramic-planter"].Id,
                ProductName = products["terra-ceramic-planter"].Name,
                ImageUrl = products["terra-ceramic-planter"].ImageUrl,
                UnitPrice = 39.00m,
                Quantity = 1,
                LineTotal = 39.00m
            });

            db.Orders.AddRange(delivered, processing);
            await db.SaveChangesAsync();
        }
    }
}
