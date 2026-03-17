using CustomUserManagement.Areas.Identity.Data;

namespace CustomUserManagement.Areas.Admin.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; } // Kan fyllas i senare när produkt-logiken är klar
        public List<ApplicationUser> RecentUsers { get; set; } = new(); // ? gör nullable
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
    }
}