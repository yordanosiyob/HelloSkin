using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using System.Security.Claims;

namespace CustomUserManagement.Controllers
{
    [Authorize]
    [Route("api/threads/{threadId}/comments")]
    [ApiController]
    public class ForumCommentsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ForumCommentsController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment(int threadId, [FromBody] CreateForumCommentDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var comment = new ForumComment
            {
                Content = dto.Content,
                ThreadId = threadId,
                UserId = userId!
            };

            _context.ForumComments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(comment);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetComments(int threadId)
        {
            var comments = await _context.ForumComments
                .Where(c => c.ThreadId == threadId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(comments);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var comment = await _context.ForumComments.FindAsync(id);

            if (comment == null) return NotFound();
            if (comment.UserId != userId) return Forbid();

            _context.ForumComments.Remove(comment);
            await _context.SaveChangesAsync();

            return Ok("Kommentaren raderad");
        }
    }

    public class CreateForumCommentDto
    {
        public string Content { get; set; } = string.Empty;
    }
}