using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Models.ViewModels;
using System.Diagnostics;

namespace CustomUserManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;

        // 🆗 LAGT TILL UserManager
        public HomeController(ApplicationContext context,
                            UserManager<ApplicationUser> userManager,
                            ILogger<HomeController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new HomeIndexViewModel
            {
                LatestProducts = await _context.Products
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.Id)
                    .Take(4)
                    .ToListAsync()
            };

            // 🔥 FAVORIT-LOGIK - KOPIERAD FRÅN ProductsController
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var favoriteIds = await _context.Favorites
                        .Where(f => f.UserId == user.Id)
                        .Select(f => f.ProductId)
                        .ToListAsync();

                    foreach (var product in vm.LatestProducts)
                    {
                        product.IsFavorite = favoriteIds.Contains(product.Id);
                    }
                }
            }

            return View(vm);
        }

        public IActionResult OmOss()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // 🔥 POLICY
        public IActionResult Privacy()
        {
            return View();
        }
        // 🔥 KUNDTJÄNST
        public IActionResult Kundtjanst()
        {
            return View();
        }
        // 🔥 KÖPVILLKOR
        public IActionResult Kopvillkor()
        {
            return View();
        }
        // 🔥 FAQ
        public IActionResult FAQ()
        {
            return View();
        }
    }

}
