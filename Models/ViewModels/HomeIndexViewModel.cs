using CustomUserManagement.Models;

namespace CustomUserManagement.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public IEnumerable<Product> LatestProducts { get; set; } = new List<Product>();
    }
}
