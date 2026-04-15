using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomUserManagement.Areas.Identity.Data;
using CustomUserManagement.Models;
using System.Security.Claims;

namespace CustomUserManagement.Controllers
{
    public class ForumController : Controller
    {
        private readonly ApplicationContext _context;

        public static readonly List<string> Kategorier = new()
        {
            "Hudvårdsrutiner",
            "Produkttips",
            "Hudproblem & råd",
            "Nyheter & trender",
            "Allmänt"
        };

        public ForumController(ApplicationContext context)
        {
            _context = context;
        }

        // GET: /Forum
        public async Task<IActionResult> Index(string? kategori)
        {
            var query = _context.ForumThreads
                .Include(t => t.User)
                .Where(t => t.IsPublished)
                .AsQueryable();

            if (!string.IsNullOrEmpty(kategori))
                query = query.Where(t => t.Category == kategori);

            var threads = await query
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Content,
                    t.CreatedAt,
                    t.UserId,
                    t.Category,
                    UserName = t.User!.UserName,
                    ImageUrl = t.User.ImageUrl,
                    CommentCount = _context.ForumComments.Count(c => c.ThreadId == t.Id)
                })
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            ViewBag.Kategorier = Kategorier;
            ViewBag.ValdKategori = kategori;

            return View(threads);
        }

        // GET: /Forum/Drafts
        [Authorize]
        public async Task<IActionResult> Drafts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var drafts = await _context.ForumThreads
                .Where(t => t.UserId == userId && !t.IsPublished)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return View(drafts);
        }

        // GET: /Forum/Create
        [Authorize]
        public IActionResult Create()
        {
            ViewBag.Kategorier = Kategorier;
            return View();
        }

        // POST: /Forum/Create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string title, string content, string category, bool publish = false)
        {
            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(content))
            {
                ModelState.AddModelError("", "Fyll i både titel och innehåll.");
                ViewBag.Kategorier = Kategorier;
                ViewBag.Title = title;
                ViewBag.Content = content;
                ViewBag.Category = category;
                return View();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var thread = new ForumThread
            {
                Title = title,
                Content = content,
                Category = string.IsNullOrEmpty(category) ? "Allmänt" : category,
                IsPublished = publish,
                UserId = userId!
            };

            _context.ForumThreads.Add(thread);
            await _context.SaveChangesAsync();

            if (publish)
                return RedirectToAction(nameof(Index));
            else
                return RedirectToAction(nameof(Drafts));
        }

        // GET: /Forum/Thread/1
        [Authorize]
        public async Task<IActionResult> Thread(int id)
        {
            var thread = await _context.ForumThreads
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (thread == null) return NotFound();

            var comments = await _context.ForumComments
                .Where(c => c.ThreadId == id && c.ParentCommentId == null)
                .Include(c => c.User)
                .Include(c => c.Replies)
                    .ThenInclude(r => r.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            ViewBag.Comments = comments;

            return View(thread);
        }

        // POST: /Forum/AddComment
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int threadId, string content, int? parentCommentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var comment = new ForumComment
            {
                Content = content,
                ThreadId = threadId,
                UserId = userId!,
                ParentCommentId = parentCommentId
            };

            _context.ForumComments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Thread), new { id = threadId });
        }

        // POST: /Forum/EditComment
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditComment(int commentId, int threadId, string content)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var comment = await _context.ForumComments
                .FirstOrDefaultAsync(c => c.Id == commentId);

            if (comment == null) return NotFound();
            if (comment.UserId != userId) return Forbid();

            comment.Content = content;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Thread), new { id = threadId });
        }

        // POST: /Forum/DeleteComment
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(int commentId, int threadId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var comment = await _context.ForumComments
                .Include(c => c.Replies)
                .FirstOrDefaultAsync(c => c.Id == commentId);

            if (comment == null) return NotFound();
            if (comment.UserId != userId) return Forbid();

            _context.ForumComments.RemoveRange(comment.Replies);
            _context.ForumComments.Remove(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Thread), new { id = threadId });
        }

        // GET: /Forum/Edit/1
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var thread = await _context.ForumThreads.FindAsync(id);

            if (thread == null) return NotFound();
            if (thread.UserId != userId) return Forbid();

            ViewBag.Kategorier = Kategorier;
            return View(thread);
        }

        // POST: /Forum/Edit/1
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string title, string content, string category, bool publish = false)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var thread = await _context.ForumThreads.FindAsync(id);

            if (thread == null) return NotFound();
            if (thread.UserId != userId) return Forbid();

            thread.Title = title;
            thread.Content = content;
            thread.Category = string.IsNullOrEmpty(category) ? "Allmänt" : category;
            thread.IsPublished = publish;
            thread.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            if (publish)
                return RedirectToAction(nameof(Thread), new { id });
            else
                return RedirectToAction(nameof(Drafts));
        }

        // POST: /Forum/DeleteThread
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteThread(int threadId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var thread = await _context.ForumThreads.FindAsync(threadId);

            if (thread == null) return NotFound();
            if (thread.UserId != userId) return Forbid();

            var comments = await _context.ForumComments
                .Where(c => c.ThreadId == threadId)
                .ToListAsync();
            _context.ForumComments.RemoveRange(comments);

            _context.ForumThreads.Remove(thread);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}