using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
namespace CustomUserManagement.Models
{
    public class OrderHistoryViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public List<Order> Orders { get; set; } = new();
    }
}
