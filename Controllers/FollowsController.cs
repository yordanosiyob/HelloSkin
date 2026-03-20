using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using System.Security.Claims;

namespace CustomUserManagement.Controllers
{
    [Authorize]
    [Route("api/follows")]
    [ApiController]
    public class FollowsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public FollowsController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> FollowUser(string userId)
        {
            var followerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (followerId == userId) return BadRequest("Du kan inte följa dig själv.");

            var alreadyFollowing = await _context.UserFollows
                .AnyAsync(f => f.FollowerId == followerId && f.FollowingId == userId);

            if (alreadyFollowing) return BadRequest("Du följer redan denna användare.");

            var follow = new UserFollow
            {
                FollowerId = followerId!,
                FollowingId = userId
            };

            _context.UserFollows.Add(follow);
            await _context.SaveChangesAsync();

            return Ok("Du följer nu användaren.");
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> UnfollowUser(string userId)
        {
            var followerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var follow = await _context.UserFollows
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == userId);

            if (follow == null) return NotFound("Du följer inte denna användare.");

            _context.UserFollows.Remove(follow);
            await _context.SaveChangesAsync();

            return Ok("Du följer inte längre användaren.");
        }

        [HttpGet("following")]
        public async Task<IActionResult> GetFollowing()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var following = await _context.UserFollows
                .Where(f => f.FollowerId == userId)
                .Include(f => f.Following)
                .Select(f => new
                {
                    f.Following!.Id,
                    f.Following.UserName,
                    f.CreatedAt
                })
                .ToListAsync();

            return Ok(following);
        }

        [HttpGet("followers")]
        public async Task<IActionResult> GetFollowers()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var followers = await _context.UserFollows
                .Where(f => f.FollowingId == userId)
                .Include(f => f.Follower)
                .Select(f => new
                {
                    f.Follower!.Id,
                    f.Follower.UserName,
                    f.CreatedAt
                })
                .ToListAsync();

            return Ok(followers);
        }
    }
}