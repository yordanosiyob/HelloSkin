using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;

namespace CustomUserManagement.Areas.Admin.Models
{
    public class AdminUserDetailViewModel
    {
        public ApplicationUser User { get; set; }
        public List<Order> Orders{ get; set; }
    }
}