using System.IO;
using System.Security.Claims;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using Microsoft.EntityFrameworkCore;

namespace CustomUserManagement.Controllers
{

    public class ProductsController : Controller
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductsController(ApplicationContext context, UserManager<ApplicationUser> userManager)
        public ProductsController(ApplicationContext context, UserManager<ApplicationUser> userManager)

        {
            _context = context;

        public async Task<IActionResult> Index()
        public async Task<IActionResult> Index()
            return await Search(null, null, null, 1);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? query, string? category, string? sortOrder, int page = 1)
        {
        {
                .Include(p => p.Category)
                .Include(p => p.Category)
                .Where(p => p.IsActive)

                .AsQueryable();
 
            if (!string.IsNullOrWhiteSpace(query))
            {
                    (p.Category != null && p.Category.Name.Contains(query)));



            }
 
            if (!string.IsNullOrEmpty(category))
            {

                    p.Category != null && p.Category.Name == category);
            }
 
            baseQuery = sortOrder switch
            {
                "price_asc" => baseQuery.OrderBy(p => p.Price),
                "price_desc" => baseQuery.OrderByDescending(p => p.Price),

                _ => baseQuery.OrderBy(p => p.Name)

 
            var totalItems = await baseQuery.CountAsync();
 
            var products = await baseQuery

                .Take(12)
                .ToListAsync();
 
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
 
            ViewBag.Query = query ?? "";
            ViewBag.Category = category;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.Page = page;
            ViewBag.TotalResults = totalItems;

            return View("Index", products);
 


        }
 
        public async Task<IActionResult> Details(int? id)
        {

                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

 


                .ToListAsync();
 
            ViewBag.Comments = comments;
 

                .Where(r => r.ProductId == id)

                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
 
                if (user != null && id.HasValue)
            {
                var user = await _userManager.GetUserAsync(User);



                {
                    var isFavorite = await _context.Favorites
                        .AnyAsync(f => f.UserId == user.Id && f.ProductId == id.Value);
 
                    ViewBag.IsFavorite = isFavorite;

            }

            return View(product);
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");
        public IActionResult Create()
        {

            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");

            return View();
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,Stock,ImageUrl,CategoryId,IsActive")] Product product)
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,Stock,ImageUrl,CategoryId,IsActive")] Product product)

        {
            if (ModelState.IsValid)
            {
                if (product.ImageFile != null)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                        ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);
                    {
                        ModelState.AddModelError("ImageFile", "Endast JPG och PNG är tillåtna.");

                        ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

                        return View(product);
                        ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);
                    {
                        ModelState.AddModelError("ImageFile", "Filen får max vara 2 MB.");

                        ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

                        return View(product);
                    }


                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }


                        await product.ImageFile.CopyToAsync(stream);

                    }
 
                    product.ImageUrl = "/images/" + fileName;
                }


            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)

            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
 
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

            return View(product);
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,Stock,ImageUrl,CategoryId,IsActive")] Product product)
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,Stock,ImageUrl,CategoryId,IsActive")] Product product)

        {
            if (id != product.Id) return NotFound();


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
                            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);
                        {
                            ModelState.AddModelError("ImageFile", "Endast JPG och PNG är tillåtna.");

                            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

                            return View(product);
                            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);
                        {
                            ModelState.AddModelError("ImageFile", "Filen får max vara 2 MB.");

                            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

                            return View(product);
                        }


                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await product.ImageFile.CopyToAsync(stream);
                        }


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

            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", product.CategoryId);

            return View(product);
        }

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
        {

 
            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);

            if (product == null) return NotFound();
 
            return View(product);
        }

        [Authorize(Roles = "Admin")]
            if (product != null) _context.Products.Remove(product);

        {
            var product = await _context.Products.FindAsync(id);

            if (product != null) _context.Products.Remove(product);

        private bool ProductExists(int id) => _context.Products.Any(e => e.Id == id);

            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> AddReview(int productId, string content, int rating)
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddReview(int productId, string content, int rating)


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

            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
 
            return RedirectToAction(nameof(Details), new { id = productId });
        public async Task<IActionResult> EditReview(int reviewId, int productId, string content, int rating)
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditReview(int reviewId, int productId, string content, int rating)

        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
 
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId);
 
            if (review == null) return NotFound();


            review.Content = content;
            review.Rating = rating;
            await _context.SaveChangesAsync();
 
            return RedirectToAction(nameof(Details), new { id = productId });
        }

        [Authorize]

        [ValidateAntiForgeryToken]

        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
 
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId);
 

            if (review.UserId != userId) return Forbid();

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
 
            return RedirectToAction(nameof(Details), new { id = productId });
        }
    }
}