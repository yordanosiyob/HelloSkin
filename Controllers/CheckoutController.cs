using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using CustomUserManagement.Services;
using CustomUserManagement.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CustomUserManagement.Controllers
{
    // NY KONTROLLER FÖR ALLA CHECKOUT-AKTIONER
    public class CheckoutController : Controller
    {
        // Dependency injection - får CartService och DbContext injicerat
        private readonly ICartService _cartService;    // Hanterar varukorg (session)
        private readonly ApplicationContext _context;  // Databasåtkomst för ordrar
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(ICartService cartService,ApplicationContext context,UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _context = context;
            _userManager = userManager;
        }

        // =====================================================
        // GET: /Checkout/Index - VISAR CHECKOUT-FORMSIDAN
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Hämta alla varukorgsrader från session via CartService
            var cartItems = await _cartService.GetCartItemsAsync();

            // Kontrollera om varukorgen är tom
            if (!cartItems.Any())
            {
                TempData["warning"] = "Din varukorg är tom!";
                return RedirectToAction("Index", "Cart"); // Tillbaka till varukorg
            }

            // ✅ FIX RAD 41: Null-säker summa-beräkning (CS8602)
            var total = cartItems
                .Where(x => x.Product != null)  // Filtrera bort null-Product
                .Sum(x => x.Product!.Price * x.Quantity);  // ! = "lita på Where-filtern"

            // Skapa ViewModel med både kundfält OCH varukorgsinnehåll
            var vm = new CheckoutViewModel
            {
                CartItems = cartItems,        // Visa vad som ska köpas
                TotalAmount = total           // Totalbelopp
            };

            return View(vm); // Renderar checkout-sidan
        }

        // =====================================================
        // POST: /Checkout/Process - BEHANDLAR FORMSUBMIT
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]  // Skydd mot CSRF-attacker
        public async Task<IActionResult> Process(CheckoutViewModel model)
        {
            // Validera formuläret (Required-attribut + kundinput)
            if (!ModelState.IsValid)
            {
                // Vid fel: hämta varukorgen igen och visa formuläret med felmeddelanden
                model.CartItems = await _cartService.GetCartItemsAsync();
                // ✅ FIX RAD 86: Null-säker summa-beräkning (CS8602)
                model.TotalAmount = model.CartItems
                    .Where(x => x.Product != null)
                    .Sum(x => x.Product!.Price * x.Quantity);
                return View("Index", model); // Visa samma sida med valideringsfel
            }

            // Hämta aktuell varukorg från session
            var cartItems = await _cartService.GetCartItemsAsync();
            // ✅ Null-säker totalbelopp
            var totalAmount = cartItems
                .Where(x => x.Product != null)
                .Sum(x => x.Product!.Price * x.Quantity);

            // SKAPA NY ORDER I DATABASEN
            var order = new Order
            {
                CustomerName = model.CustomerName,     // Från formuläret
                Address = model.Address,              // Från formuläret
                City = model.City,                    // Från formuläret
                ZipCode = model.ZipCode,              // Från formuläret
                TotalAmount = totalAmount,            // Beräknat från varukorg
                // Kopiera alla varukorgsrader till orderdetaljer
                OrderItems = cartItems.Select(x => new OrderItem
                {
                    ProductId = x.ProductId,                    // Original produkt-ID
                    // ✅ FIX RAD 65: Använder Name (från din Product.cs) + null-coalescing (CS8602)
                    ProductName = x.Product?.Name ?? "Okänd produkt",
                    // ✅ FIX RAD 71: Null-coalescing för pris (CS8602)
                    Price = x.Product?.Price ?? 0m,
                    Quantity = x.Quantity                       // Antal från varukorg
                }).ToList()
            };

            // Spara ordern i databasen
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();  // Skapar både Order + OrderItems

            // TÖM VARUKORGEN efter lyckat köp
            await _cartService.ClearCartAsync();

            // Visa bekräftelsesida med order-ID
            TempData["success"] = $"Tack för din beställning! Ordernummer: {order.Id}";
            return RedirectToAction("Confirmation", new { id = order.Id });
        }

        // =====================================================
        // GET: /Checkout/Confirmation/5 - BEKRÄFTELSE SIDAN
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            // Hämta order med alla detaljer från databasen
            [HttpGet]
            public async Task<IActionResult> Index()
            {
                // Hämta alla varukorgsrader från session
                var cartItems = await _cartService.GetCartItemsAsync();

                if (!cartItems.Any())
                {
                    TempData["warning"] = "Din varukorg är tom!";
                    return RedirectToAction("Index", "Cart");
                }

                // ✅ Hämta inloggad användare + EMAIL
                CustomerInfo customerInfo = new CustomerInfo(); // Default tom

                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        customerInfo = new CustomerInfo
                        {
                            CustomerName = user.UserName ?? user.Email ?? "",  // UserName FÖRST, sen Email
                            Email = user.Email ?? "",                          // ✅ EMAIL alltid med!
                            Address = user.Address ?? "",
                            City = user.City ?? "",
                            ZipCode = user.ZipCode ?? ""
                        };
                    }
                }

                // Beräkna totalbelopp
                var total = cartItems.Where(x => x.Product != null).Sum(x => x.Product!.Price * x.Quantity);

                var vm = new CheckoutViewModel
                {
                    CustomerName = customerInfo.CustomerName,    // Auto-fyllt!
                    Email = customerInfo.Email,                  // ✅ NY: Email visas!
                    Address = customerInfo.Address,              // Auto-fyllt!
                    City = customerInfo.City,                    // Auto-fyllt!
                    ZipCode = customerInfo.ZipCode,              // Auto-fyllt!
                    CartItems = cartItems,
                    TotalAmount = total
                };

                return View(vm);
            }

        }
    }
}