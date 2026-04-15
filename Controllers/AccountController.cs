using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using System.Security.Claims;

namespace CustomUserManagement.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationContext _context;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            ApplicationContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ProfileImage(string userId)
        {
            var placeholderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "images",
                "profileplaceholder.png");

            if (string.IsNullOrWhiteSpace(userId))
                return PhysicalFile(placeholderPath, "image/png");

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null ||
                user.ProfileImageData == null ||
                user.ProfileImageData.Length == 0 ||
                string.IsNullOrWhiteSpace(user.ProfileImageContentType))
            {
                return PhysicalFile(placeholderPath, "image/png");
            }

            return File(user.ProfileImageData, user.ProfileImageContentType);
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var model = new ProfileViewModel { User = user };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProfileImage()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            user.ProfileImageData = null;
            user.ProfileImageContentType = null;

            await _userManager.UpdateAsync(user);

            return RedirectToAction("Profile");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            user.FirstName = model.User.FirstName;
            user.LastName = model.User.LastName;
            user.PhoneNumber = model.User.PhoneNumber;
            user.Address = model.User.Address;
            user.City = model.User.City;
            user.ZipCode = model.User.ZipCode;
            user.BirthDate = model.User.BirthDate;

            if (model.User.ImageFile != null && model.User.ImageFile.Length > 0)
            {
                var allowedTypes = new[] { "image/jpeg", "image/png" };

                if (!allowedTypes.Contains(model.User.ImageFile.ContentType))
                {
                    ModelState.AddModelError("User.ImageFile", "Endast JPG och PNG är tillåtna.");
                    return View(model);
                }

                using var memoryStream = new MemoryStream();
                await model.User.ImageFile.CopyToAsync(memoryStream);

                // Skriver över gammal bild automatiskt
                user.ProfileImageData = memoryStream.ToArray();
                user.ProfileImageContentType = model.User.ImageFile.ContentType;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Kunde inte uppdatera profilen");
                return View(model);
            }

            return RedirectToAction("Profile");
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CheckFavorite(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isFavorite = await _context.Favorites
                .AnyAsync(f => f.UserId == user.Id && f.ProductId == productId);

            return Json(new { isFavorite });
        }

        public class ToggleFavoriteRequest
        {
            public int ProductId { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> Favoriter()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var favoriteIds = await _context.Favorites
                .Where(f => f.UserId == user.Id)
                .Select(f => f.ProductId)
                .ToListAsync();

            var favoriteProducts = new List<Product>();
            if (favoriteIds != null && favoriteIds.Any())
            {
                favoriteProducts = await _context.Products
                    .Where(p => p.IsActive && favoriteIds.Contains(p.Id))
                    .ToListAsync();
            }

            var model = new FavoritesViewModel
            {
                User = user,
                Favorites = favoriteProducts
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleFavorite([FromBody] ToggleFavoriteRequest? request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || request == null || request.ProductId <= 0)
                return Json(new { success = false, isFavorite = false });

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.Favorites
                    .Where(f => f.ProductId == request.ProductId && f.UserId == userId)
                    .FirstOrDefaultAsync();

                bool isNowFavorite;
                if (existing != null)
                {
                    _context.Favorites.Remove(existing);
                    isNowFavorite = false;
                }
                else
                {
                    _context.Favorites.Add(new Favorite { UserId = userId, ProductId = request.ProductId });
                    isNowFavorite = true;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Json(new { success = true, isFavorite = isNowFavorite });
            }
            catch
            {
                await transaction.RollbackAsync();
                return Json(new { success = false, isFavorite = false });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Orderhistorik()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var allOrders = await _context.Orders
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var userNamePart = $"{user.FirstName} {user.LastName}".Trim();
            var userEmailPart = user.Email?.Split('@')[0] ?? "";

            var userOrders = allOrders.Where(o =>
                o.CustomerName != null && (
                    o.CustomerName.Contains(user.FirstName ?? "") ||
                    o.CustomerName.Contains(user.LastName ?? "") ||
                    o.CustomerName.Contains(userNamePart) ||
                    o.CustomerName.Contains(userEmailPart)
                )
            ).ToList();

            var model = new OrderHistoryViewModel
            {
                User = user,
                Orders = userOrders
            };
            return View(model);
        }

        public IActionResult Community() => View();
        public IActionResult Settings() => View();
    }
}