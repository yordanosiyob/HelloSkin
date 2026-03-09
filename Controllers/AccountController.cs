using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;


namespace CustomUserManagement.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationContext _context;

        public AccountController(UserManager<ApplicationUser> userManager, ApplicationContext context)
        {
            _userManager = userManager;
            _context = context;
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

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Kunde inte uppdatera profilen");
                return View(model);
            }
            return RedirectToAction("Profile");
        }

        [HttpGet]
        public async Task<IActionResult> Favoriter()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var model = new FavoritesViewModel
            {
                User = user,
                Favorites = new List<Product>()
            };
            return View(model);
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

            // FIX: Bredare filtrering - matcha på namn ELLER email
            var userNamePart = $"{user.FirstName} {user.LastName}".Trim();
            var userEmailPart = user.Email?.Split('@')[0] ?? "";

            var userOrders = allOrders.Where(o =>
                (o.CustomerName != null && (
                    o.CustomerName.Contains(user.FirstName ?? "") ||
                    o.CustomerName.Contains(user.LastName ?? "") ||
                    o.CustomerName.Contains(userNamePart) ||
                    o.CustomerName.Contains(userEmailPart)
                ))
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
