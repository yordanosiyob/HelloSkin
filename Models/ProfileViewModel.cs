using CustomUserManagement.Areas.Identity.Data;
namespace CustomUserManagement.Models
{
    public class ProfileViewModel
    {
        public ApplicationUser User { get; set; } = null!;
    }
}
