using System.ComponentModel.DataAnnotations;
using CustomUserManagement.Areas.Identity.Data;

namespace CustomUserManagement.Models
{
    public class UserFollow
    {
        public int Id { get; set; }

        public string FollowerId { get; set; } = string.Empty;
        public ApplicationUser? Follower { get; set; }

        public string FollowingId { get; set; } = string.Empty;
        public ApplicationUser? Following { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}