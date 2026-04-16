using Microsoft.AspNetCore.Mvc;
using CustomUserManagement.Models;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Services;

namespace CustomUserManagement.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // GET: /Cart/Index - Visa korgen
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cartItems = await _cartService.GetCartItemsAsync();
            return View(cartItems);
        }

        // GET: /Cart/AddToCart/5
        // GET: /Cart/AddToCart/5
        [HttpGet]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            await _cartService.AddToCartAsync(productId, quantity);
            TempData["success"] = "Produkt tillagd i korgen!";
            var referer = Request.Headers["Referer"].ToString();
            return !string.IsNullOrEmpty(referer)
                ? Redirect(referer)
                : RedirectToAction("Index", "Products");
        }

        // POST: /Cart/AddToCart (AJAX-kompatibel)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId)
        {
            await _cartService.AddToCartAsync(productId, 1);
            return Json(new { success = true, message = "Tillagd i korgen!" });
        }

        // POST: /Cart/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int productId, int quantity)
        {
            if (quantity < 1)
                quantity = 1;

            await _cartService.UpdateQuantityAsync(productId, quantity);
            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int productId)
        {
            await _cartService.RemoveFromCartAsync(productId);
            TempData["success"] = "Produkt borttagen från varukorgen!";
            return RedirectToAction("Index");
        }

        // GET: /Cart/Clear
        [HttpGet]
        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearCartAsync();
            TempData["success"] = "Korgen är tömd!";
            return RedirectToAction("Index");
        }

        // GET: /Cart/GetCartCount
        [HttpGet]
        public async Task<int> GetCartCount()
        {
            var count = await _cartService.GetCartItemCountAsync();
            return count;
        }
    }
}