using CustomUserManagement.Areas.Admin.Models;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomUserManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Endast användare med rollen Admin kommer in
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationContext _context;

        public AdminController(UserManager<ApplicationUser> userManager, ApplicationContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // Kundregister - Visar alla användare
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }
        // Lägg till i din controller:
        public async Task<IActionResult> Index()
        {
            var allUsers = await _userManager.Users.ToListAsync();
            var orders = await _context.Orders.ToListAsync();

            var model = new AdminDashboardViewModel
            {
                TotalUsers = allUsers.Count,
                TotalOrders = orders.Count,
                TotalRevenue = orders.Sum(o => o.TotalAmount),
                // Vi hämtar de 5 senaste användarna som exempel
                RecentUsers = allUsers
                    .OrderByDescending(u => u.Id)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }

        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> UserDetails(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound();

            var orders = await _context.Orders
                .Where(o => o.UserId == id)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var model = new AdminUserDetailsViewModel
            {
                User = user,
                Orders = orders
            };

            return View(model);

        }
    }

}