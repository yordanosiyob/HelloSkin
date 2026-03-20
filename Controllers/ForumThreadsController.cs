using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using System.Security.Claims;

namespace CustomUserManagement.Controllers
{
    [Authorize]
    [Route("api/threads")]
    [ApiController]
    public class ForumThreadsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ForumThreadsController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateThread([FromBody] CreateForumThreadDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var thread = new ForumThread
            {
                Title = dto.Title,
                Content = dto.Content,
                UserId = userId!
            };

            _context.ForumThreads.Add(thread);
            await _context.SaveChangesAsync();

            return Ok(thread);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetThreads()
        {
            var threads = await _context.ForumThreads
                .Include(t => t.User)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Content,
                    t.CreatedAt,
                    UserName = t.User!.UserName,
                    CommentCount = _context.ForumComments.Count(c => c.ThreadId == t.Id)
                })
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Ok(threads);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetThread(int id)
        {
            var thread = await _context.ForumThreads
                .Include(t => t.User)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Content,
                    t.CreatedAt,
                    UserName = t.User!.UserName,
                    CommentCount = _context.ForumComments.Count(c => c.ThreadId == t.Id)
                })
                .FirstOrDefaultAsync(t => t.Id == id);

            if (thread == null) return NotFound();

            return Ok(thread);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateThread(int id, [FromBody] CreateForumThreadDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var thread = await _context.ForumThreads.FindAsync(id);

            if (thread == null) return NotFound();
            if (thread.UserId != userId) return Forbid();

            thread.Title = dto.Title;
            thread.Content = dto.Content;

            await _context.SaveChangesAsync();

            return Ok(thread);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteThread(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var thread = await _context.ForumThreads.FindAsync(id);

            if (thread == null) return NotFound();
            if (thread.UserId != userId) return Forbid();

            _context.ForumThreads.Remove(thread);
            await _context.SaveChangesAsync();

            return Ok("Tråden raderad");
        }
    }

    public class CreateForumThreadDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}