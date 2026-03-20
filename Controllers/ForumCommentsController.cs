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
                UserId = userId!,
                ParentCommentId = dto.ParentCommentId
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
                .Where(c => c.ThreadId == threadId && c.ParentCommentId == null)
                .Include(c => c.User)
                .Include(c => c.Replies)
                    .ThenInclude(r => r.User)
                .Select(c => new
                {
                    c.Id,
                    c.Content,
                    c.CreatedAt,
                    UserName = c.User!.UserName,
                    Replies = c.Replies.Select(r => new
                    {
                        r.Id,
                        r.Content,
                        r.CreatedAt,
                        UserName = r.User!.UserName
                    })
                })
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(comments);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int threadId, int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var comment = await _context.ForumComments
                .FirstOrDefaultAsync(c => c.Id == id && c.ThreadId == threadId);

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
        public int? ParentCommentId { get; set; }
    }
}