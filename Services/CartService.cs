using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CustomUserManagement.Services
{
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationContext _context;

        public CartService(IHttpContextAccessor httpContextAccessor, ApplicationContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        private ISession Session => _httpContextAccessor.HttpContext?.Session ?? throw new InvalidOperationException("Session is not available");

        public async Task<List<CartItem>> GetCartItemsAsync()
        {
            var cartJson = Session.GetString("CartItems") ?? "";
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            var cartDtos = JsonSerializer.Deserialize<List<CartItemDto>>(cartJson) ?? new List<CartItemDto>();
            var cartItems = new List<CartItem>();

            foreach (var dto in cartDtos)
            {
                var item = new CartItem
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };
                item.Product = await _context.Products.FirstOrDefaultAsync(p => p.Id == dto.ProductId);
                cartItems.Add(item);
            }

            return cartItems;
        }

        public Task AddToCartAsync(int productId, int quantity = 1)
        {
            var cartJson = Session.GetString("CartItems") ?? "";
            var cartDtos = string.IsNullOrEmpty(cartJson)
                ? new List<CartItemDto>()
                : JsonSerializer.Deserialize<List<CartItemDto>>(cartJson) ?? new List<CartItemDto>();

            var existingItem = cartDtos.FirstOrDefault(x => x.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cartDtos.Add(new CartItemDto { ProductId = productId, Quantity = quantity });
            }

            Session.SetString("CartItems", JsonSerializer.Serialize(cartDtos));
            return Task.CompletedTask;
        }

        public Task UpdateQuantityAsync(int productId, int quantity)
        {
            var cartJson = Session.GetString("CartItems") ?? "";
            var cartDtos = string.IsNullOrEmpty(cartJson)
                ? new List<CartItemDto>()
                : JsonSerializer.Deserialize<List<CartItemDto>>(cartJson) ?? new List<CartItemDto>();

            var item = cartDtos.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    cartDtos.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                Session.SetString("CartItems", JsonSerializer.Serialize(cartDtos));
            }
            return Task.CompletedTask;
        }

        public Task RemoveFromCartAsync(int productId)
        {
            var cartJson = Session.GetString("CartItems") ?? "";
            var cartDtos = string.IsNullOrEmpty(cartJson)
                ? new List<CartItemDto>()
                : JsonSerializer.Deserialize<List<CartItemDto>>(cartJson) ?? new List<CartItemDto>();

            var item = cartDtos.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                cartDtos.Remove(item);
                Session.SetString("CartItems", JsonSerializer.Serialize(cartDtos));
            }
            return Task.CompletedTask;
        }

        public Task ClearCartAsync()
        {
            Session.Clear();
            return Task.CompletedTask;
        }

        public Task<int> GetCartItemCountAsync()
        {
            var cartJson = Session.GetString("CartItems") ?? "";
            if (string.IsNullOrEmpty(cartJson)) return Task.FromResult(0);

            var cartDtos = JsonSerializer.Deserialize<List<CartItemDto>>(cartJson) ?? new List<CartItemDto>();
            return Task.FromResult(cartDtos.Sum(x => x.Quantity));
        }
    }
}
