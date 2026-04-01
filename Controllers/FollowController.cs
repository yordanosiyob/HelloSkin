using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Areas.Identity.Data;
using System.Security.Claims;

namespace CustomUserManagement.Controllers
{
    [Authorize]
    public class FollowController : Controller
    {
        private readonly ApplicationContext _context;

        public FollowController(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var followingIds = await _context.UserFollows
                .Where(f => f.FollowerId == userId)
                .Select(f => f.FollowingId)
                .ToListAsync();

            var users = await _context.Users
                .Where(u => u.Id != userId)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    IsFollowing = followingIds.Contains(u.Id)
                })
                .ToListAsync();

            var threads = await _context.ForumThreads
                .Where(t => followingIds.Contains(t.UserId))
                .Include(t => t.User)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            var comments = await _context.ForumComments
                .Where(c => followingIds.Contains(c.UserId) && c.ParentCommentId == null)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            ViewBag.Users = users;
            ViewBag.Threads = threads;
            ViewBag.Comments = comments;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Follow(string followingId)
        {
            var followerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (followerId == followingId) return BadRequest();

            var already = await _context.UserFollows
                .AnyAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);

            if (!already)
            {
                _context.UserFollows.Add(new CustomUserManagement.Models.UserFollow
                {
                    FollowerId = followerId!,
                    FollowingId = followingId
                });
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unfollow(string followingId)
        {
            var followerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var follow = await _context.UserFollows
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);

            if (follow != null)
            {
                _context.UserFollows.Remove(follow);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}