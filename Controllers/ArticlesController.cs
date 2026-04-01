using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using System.Security.Claims;

namespace CustomUserManagement.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly ApplicationContext _context;

        public ArticlesController(ApplicationContext context)
        {
            _context = context;
        }

        // GET: /Articles
        public async Task<IActionResult> Index()
        {
            var articles = await _context.Articles
                .Where(a => a.IsPublished)
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(articles);
        }

        // GET: /Articles/Details/1
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var article = await _context.Articles
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == id && a.IsPublished);

            if (article == null) return NotFound();

            return View(article);
        }

        // GET: /Articles/Create
        [Authorize]
        public IActionResult Create() => View();

        // POST: /Articles/Create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string title, string content, bool publish = false)
        {
            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(content))
            {
                ModelState.AddModelError("", "Fyll i både titel och innehåll.");
                return View();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var article = new Article
            {
                Title = title,
                Content = content,
                IsPublished = publish,
                UserId = userId!
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Articles/Edit/1
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var article = await _context.Articles.FindAsync(id);

            if (article == null) return NotFound();
            if (article.UserId != userId) return Forbid();

            return View(article);
        }

        // POST: /Articles/Edit/1
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string title, string content, bool publish = false)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var article = await _context.Articles.FindAsync(id);

            if (article == null) return NotFound();
            if (article.UserId != userId) return Forbid();

            article.Title = title;
            article.Content = content;
            article.IsPublished = publish;
            article.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: /Articles/Delete/1
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var article = await _context.Articles.FindAsync(id);

            if (article == null) return NotFound();
            if (article.UserId != userId) return Forbid();

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Articles/Drafts
        [Authorize]
        public async Task<IActionResult> Drafts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var drafts = await _context.Articles
                .Where(a => a.UserId == userId && !a.IsPublished)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(drafts);
        }
    }
}