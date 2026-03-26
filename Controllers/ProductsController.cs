using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomUserManagement.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductsController(ApplicationContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ✅ PUBLIK för KUNDER - Index anropar Search
        public async Task<IActionResult> Index(string? category)
        {
            return await Search(category: category, query: null, sortOrder: null);
        }

        // ✅ SÖK & SORTERING - Choice B (Endast rubrik/kategori)
        [HttpGet]
        public async Task<IActionResult> Search(string? query, string? category, string? sortOrder, int page = 1)
        {
            var baseQuery = _context.Products.Where(p => p.IsActive).AsQueryable();

            // 1. Sökning (Namn och Kategori)
            if (!string.IsNullOrWhiteSpace(query))
            {
                baseQuery = baseQuery.Where(p =>
                    (p.Name != null && p.Name.Contains(query)) ||
                    (p.Category != null && p.Category.Contains(query)));
            }

            // 2. Kategori-filter
            if (!string.IsNullOrEmpty(category))
            {
                baseQuery = baseQuery.Where(p => p.Category == category);
            }

            // 3. Sortering
            baseQuery = sortOrder switch
            {
                "price_asc" => baseQuery.OrderBy(p => p.Price),
                "price_desc" => baseQuery.OrderByDescending(p => p.Price),
                "newest" => baseQuery.OrderByDescending(p => p.Id),
                _ => baseQuery.OrderBy(p => p.Name)
            };

            // 4. Paginering
            var totalItems = await baseQuery.CountAsync();
            var products = await baseQuery
                .Skip((page - 1) * 12)
                .Take(12)
                .ToListAsync();

            // 5. Favorit-logik
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var favoriteIds = await _context.Favorites
                        .Where(f => f.UserId == user.Id)
                        .Select(f => f.ProductId)
                        .ToListAsync();

                    foreach (var product in products)
                    {
                        product.IsFavorite = favoriteIds.Contains(product.Id);
                    }
                }
            }

            // 6. ViewBag data
            ViewBag.Query = query ?? "";
            ViewBag.Category = category;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.Page = page;
            ViewBag.TotalResults = totalItems;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / 12);
            ViewBag.SelectedCategory = category;

            return View("Index", products);
        }

        // ✅ PRODUKTDETALJER
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            if (product == null) return NotFound();

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null && id.HasValue)
                {
                    var isFavorite = await _context.Favorites
                        .AnyAsync(f => f.UserId == user.Id && f.ProductId == id.Value);
                    ViewBag.IsFavorite = isFavorite;
                }
            }

            return View(product);
        }

        // ✅ ADMIN: SKAPA
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,Stock,ImageUrl,Category,IsActive")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                TempData["success"] = "Produkt skapad!";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // ✅ ADMIN: REDIGERA
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,Stock,ImageUrl,Category,IsActive")] Product product)
        {
            if (id != product.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    TempData["success"] = "Produkt uppdaterad!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // ✅ ADMIN: RADERA
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            TempData["success"] = "Produkt raderad!";
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id) => _context.Products.Any(e => e.Id == id);
    }
}