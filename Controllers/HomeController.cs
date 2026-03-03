using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using CustomUserManagement.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CustomUserManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationContext _context;

        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationContext context, ILogger<HomeController> logger)
        {
            _context = context;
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
    }
}
