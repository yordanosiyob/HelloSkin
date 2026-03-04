using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;  // FIX: UserManager
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Services;
using CustomUserManagement.Models;
using CustomUserManagement.ViewModels;

namespace CustomUserManagement.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly ApplicationContext _context;
        private readonly UserManager<ApplicationUser> _userManager;  // FIX: UserManager

        public CheckoutController(
            ICartService cartService,
            ApplicationContext context,
            UserManager<ApplicationUser> userManager)  // FIX: Constructor
        {
            _cartService = cartService;
            _context = context;
            _userManager = userManager;
        }

        // =====================================================
        // GET: /Checkout/Index - CHECKOUT SIDAN
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cartItems = await _cartService.GetCartItemsAsync();

            if (!cartItems.Any())
            {
                TempData["warning"] = "Din varukorg är tom!";
                return RedirectToAction("Index", "Cart");
            }

            // FIX: Auto-fyll kundinfo för inloggade
            CustomerInfo customerInfo = new CustomerInfo();

            // Hämta inloggad användare (SAKERT)
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    customerInfo = new CustomerInfo
                    {
                        CustomerName = user.UserName ?? (user.FirstName + " " + user.LastName).Trim() ?? user.Email ?? "Kund",
                        Email = user.Email ?? "",
                        Address = "",    
                        City = "",       
                        ZipCode = ""     
                    };
                }
            }

            var total = cartItems.Where(x => x.Product != null).Sum(x => x.Product!.Price * x.Quantity);

            var vm = new CheckoutViewModel
            {
                CustomerName = customerInfo.CustomerName,
                Email = customerInfo.Email,
                Address = customerInfo.Address,
                City = customerInfo.City,
                ZipCode = customerInfo.ZipCode,
                CartItems = cartItems,
                TotalAmount = total
            };

            return View(vm);
        }

        // =====================================================
        // POST: /Checkout/Process - BEHANDLA KÖP
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Process(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.CartItems = await _cartService.GetCartItemsAsync();
                model.TotalAmount = model.CartItems.Where(x => x.Product != null).Sum(x => x.Product!.Price * x.Quantity);
                return View("Index", model);
            }

            var cartItems = await _cartService.GetCartItemsAsync();
            var totalAmount = cartItems.Where(x => x.Product != null).Sum(x => x.Product!.Price * x.Quantity);

            var order = new Order
            {
                CustomerName = model.CustomerName,
                Address = model.Address,
                City = model.City,
                ZipCode = model.ZipCode,
                TotalAmount = totalAmount,
                OrderItems = cartItems.Select(x => new OrderItem
                {
                    ProductId = x.ProductId,
                    ProductName = x.Product?.Name ?? "Okänd produkt",
                    Price = x.Product?.Price ?? 0m,
                    Quantity = x.Quantity
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await _cartService.ClearCartAsync();

            TempData["success"] = $"Tack! Ordernummer: {order.Id}";
            return RedirectToAction("Confirmation", new { id = order.Id });
        }

        // =====================================================
        // GET: /Checkout/Confirmation/5 - BEKRÄFTELSEN
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)  // FIX: Returnerar alltid!
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();  // FIX: Returnerar NotFound!
            }

            return View(order);  // FIX: Returnerar View!
        }
    }
}
