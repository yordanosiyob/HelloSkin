using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
namespace CustomUserManagement.Models
{
    public class FavoritesViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public List<Product> Favorites { get; set; } = new();
    }
}
