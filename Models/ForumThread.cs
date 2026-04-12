using System.ComponentModel.DataAnnotations;
using CustomUserManagement.Areas.Identity.Data;

namespace CustomUserManagement.Models
{
    public class ForumThread
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public string Category { get; set; } = "Allmänt";

        public bool IsPublished { get; set; } = true;

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }
    }
}