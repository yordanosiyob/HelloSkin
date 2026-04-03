using System.IO;

using System.Security.Claims;

using CustomUserManagement.Areas.Identity.Data;

using CustomUserManagement.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

using Microsoft.EntityFrameworkCore;
 
namespace CustomUserManagement.Controllers

{

    public class ProductsController : Controller

    {

        private readonly ApplicationContext _context;

        public ProductsController(ApplicationContext context)
        {

            _context = context;
        }
 
        public async Task<IActionResult> Index()

        {
            var query = _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .AsQueryable();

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
                query = query.Where(p => p.Category != null && p.Category.Name == category);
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

            ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(products);
        }

            return View("Index", products);

        }

        // ✅ PRODUKTDETALJER
        public async Task<IActionResult> Details(int? id)

        {

            if (id == null) return NotFound();
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            if (product == null) return NotFound();

            // === KOMMENTARSFUNKTION (tillagd av Yordanos) ===
            var comments = await _context.Comments

                .Where(c => c.ProductId == id && c.ParentCommentId == null)

                .Include(c => c.User)

                .Include(c => c.Replies)

                    .ThenInclude(r => r.User)

                .OrderByDescending(c => c.CreatedAt)

                .ToListAsync();
            ViewBag.Comments = comments;
            // === SLUT KOMMENTARSFUNKTION (Yordanos) ===

            // === RECENSIONSFUNKTION ===
            var reviews = await _context.Reviews

                .Where(r => r.ProductId == id)

                .Include(r => r.User)

                .OrderByDescending(r => r.CreatedAt)

                .ToListAsync();
            ViewBag.Reviews = reviews;
            // === SLUT RECENSIONSFUNKTION ===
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

        public IActionResult Create()

        {

            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");

            return View();

        }
 
        [Authorize(Roles = "Admin")]

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,Stock,ImageUrl,CategoryId,IsActive")] Product product)

        {

            if (ModelState.IsValid)

            {

                if (product.ImageFile != null)

                {

                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

                    var extension = Path.GetExtension(product.ImageFile.FileName).ToLower();
 
                    if (!allowedExtensions.Contains(extension))

                    {

                        ModelState.AddModelError("ImageFile", "Endast JPG och PNG är tillåtna.");
                        return View(product);

                    }
 
                    if (product.ImageFile.Length > 2 * 1024 * 1024)

                    {

                        ModelState.AddModelError("ImageFile", "Filen får max vara 2 MB.");
                        return View(product);

                    }
 
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                    Directory.CreateDirectory(uploadsFolder);
 
                    string fileName = Guid.NewGuid().ToString() + extension;

                    string filePath = Path.Combine(uploadsFolder, fileName);
 
                    using (var stream = new FileStream(filePath, FileMode.Create))

                    {

                        await product.ImageFile.CopyToAsync(stream);

                    }
 
                    product.ImageUrl = "/images/" + fileName;

                }
 
                _context.Add(product);

                await _context.SaveChangesAsync();

                TempData["success"] = "Produkt skapad!";

                return RedirectToAction(nameof(Index));

            }
 
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

            return View(product);

        }

        // ✅ ADMIN: REDIGERA
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int? id)

        {

            if (id == null) return NotFound();
 
            var product = await _context.Products.FindAsync(id);

            if (product == null) return NotFound();
 
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

            return View(product);

        }
 
        [Authorize(Roles = "Admin")]

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,Stock,ImageUrl,CategoryId,IsActive")] Product product)

        {

            if (id != product.Id) return NotFound();
 
            if (ModelState.IsValid)

            {

                var existingProduct = await _context.Products

                    .AsNoTracking()

                    .FirstOrDefaultAsync(p => p.Id == id);
 
                if (existingProduct == null) return NotFound();
 
                try

                {

                    if (product.ImageFile != null)

                    {

                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

                        var extension = Path.GetExtension(product.ImageFile.FileName).ToLower();
 
                        if (!allowedExtensions.Contains(extension))

                        {

                            ModelState.AddModelError("ImageFile", "Endast JPG och PNG är tillåtna.");
                            return View(product);

                        }
 
                        if (product.ImageFile.Length > 2 * 1024 * 1024)

                        {

                            ModelState.AddModelError("ImageFile", "Filen får max vara 2 MB.");
                            return View(product);

                        }
 
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                        Directory.CreateDirectory(uploadsFolder);
 
                        string fileName = Guid.NewGuid().ToString() + extension;

                        string filePath = Path.Combine(uploadsFolder, fileName);
 
                        using (var stream = new FileStream(filePath, FileMode.Create))

                        {

                            await product.ImageFile.CopyToAsync(stream);

                        }
 
                        product.ImageUrl = "/images/" + fileName;

                    }

                    else

                    {

                        product.ImageUrl = existingProduct.ImageUrl;

                    }
 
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
 
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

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

            if (product != null) _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["success"] = "Produkt raderad!";

            return RedirectToAction(nameof(Index));

        }
 
        private bool ProductExists(int id) => _context.Products.Any(e => e.Id == id);

        // === KOMMENTARSFUNKTION: AddComment, EditComment och DeleteComment (tillagd av Yordanos) ===

        [Authorize]

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddComment(int productId, string content, int? parentCommentId)

        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
 
            var comment = new Comment

            {

                Content = content,

                ProductId = productId,

                UserId = userId!,

                ParentCommentId = parentCommentId

            };
 
            _context.Comments.Add(comment);

            await _context.SaveChangesAsync();
 
            return RedirectToAction(nameof(Details), new { id = productId });

        }
 
        [Authorize]

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditComment(int commentId, int productId, string content)

        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var comment = await _context.Comments
                .FirstOrDefaultAsync(c => c.Id == commentId);

            if (comment == null) return NotFound();

            if (comment.UserId != userId) return Forbid();
 
            comment.Content = content;

            await _context.SaveChangesAsync();
 
            return RedirectToAction(nameof(Details), new { id = productId });

        }
 
        [Authorize]

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteComment(int commentId, int productId)

        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
 
            var comment = await _context.Comments

                .Include(c => c.Replies)

                .FirstOrDefaultAsync(c => c.Id == commentId);
 
            if (comment == null) return NotFound();

            if (comment.UserId != userId) return Forbid();
 
            _context.Comments.RemoveRange(comment.Replies);

            _context.Comments.Remove(comment);

            await _context.SaveChangesAsync();
 
            return RedirectToAction(nameof(Details), new { id = productId });

        }

        // === SLUT KOMMENTARSFUNKTION (Yordanos) ===

        // === RECENSIONSFUNKTION ===

        [Authorize]

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddReview(int productId, string content, int rating)

        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
 
            var existing = await _context.Reviews

                .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == userId);
 
            if (existing != null)

            {

                TempData["error"] = "Du har redan recenserat den här produkten.";

                return RedirectToAction(nameof(Details), new { id = productId });

            }
 
            var review = new Review

            {

                Content = content,

                Rating = rating,

                ProductId = productId,

                UserId = userId!

            };
 
            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();
 
            return RedirectToAction(nameof(Details), new { id = productId });

        }
 
        [Authorize]

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditReview(int reviewId, int productId, string content, int rating)

        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == reviewId);

            if (review == null) return NotFound();

            if (review.UserId != userId) return Forbid();
 
            review.Content = content;

            review.Rating = rating;

            await _context.SaveChangesAsync();
 
            return RedirectToAction(nameof(Details), new { id = productId });

        }
 
        [Authorize]

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteReview(int reviewId, int productId)

        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == reviewId);

            if (review == null) return NotFound();

            if (review.UserId != userId) return Forbid();
 
            _context.Reviews.Remove(review);

            await _context.SaveChangesAsync();
 
            return RedirectToAction(nameof(Details), new { id = productId });

        }

        // === SLUT RECENSIONSFUNKTION ===
    }

}
 