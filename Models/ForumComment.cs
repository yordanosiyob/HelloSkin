using System.ComponentModel.DataAnnotations;
using CustomUserManagement.Areas.Identity.Data;

namespace CustomUserManagement.Models
{
    public class ForumComment
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int ThreadId { get; set; }
        public ForumThread? Thread { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? ParentCommentId { get; set; }
        public ForumComment? ParentComment { get; set; }
        public ICollection<ForumComment> Replies { get; set; } = new List<ForumComment>();
    }
}