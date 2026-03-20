using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using System.Security.Claims;

namespace CustomUserManagement.Controllers
{
    [Authorize]
    [Route("api/articles")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ArticlesController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateArticle([FromBody] CreateArticleDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var article = new Article
            {
                Title = dto.Title,
                Content = dto.Content,
                IsPublished = false,
                UserId = userId!
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            return Ok(article);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArticle(int id, [FromBody] CreateArticleDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var article = await _context.Articles.FindAsync(id);

            if (article == null) return NotFound();
            if (article.UserId != userId) return Forbid();

            article.Title = dto.Title;
            article.Content = dto.Content;
            article.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(article);
        }

        [HttpPut("{id}/publish")]
        public async Task<IActionResult> PublishArticle(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var article = await _context.Articles.FindAsync(id);

            if (article == null) return NotFound();
            if (article.UserId != userId) return Forbid();

            article.IsPublished = true;
            article.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(article);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetArticles()
        {
            var articles = await _context.Articles
                .Where(a => a.IsPublished)
                .Include(a => a.User)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Content,
                    a.CreatedAt,
                    a.UpdatedAt,
                    UserName = a.User!.UserName
                })
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return Ok(articles);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetArticle(int id)
        {
            var article = await _context.Articles.FindAsync(id);

            if (article == null) return NotFound();

            return Ok(article);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var article = await _context.Articles.FindAsync(id);

            if (article == null) return NotFound();
            if (article.UserId != userId) return Forbid();

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();

            return Ok("Artikeln raderad");
        }
    }

    public class CreateArticleDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}