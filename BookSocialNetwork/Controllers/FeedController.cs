using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BookSocialNetwork.Models;

namespace BookSocialNetwork.Controllers
{
    public class FeedController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FeedController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string search)
        {
  
            var query = _context.BookCatalogs
                .Include(c => c.Books)
                    .ThenInclude(b => b.Comments)
                    .ThenInclude(com => com.Author)
                .Where(c => c.Books.Any(b => b.IsPublic))
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.Title.ToLower().Contains(search.ToLower())
                                      || c.Author.ToLower().Contains(search.ToLower()));
            }

            var catalogs = await query.ToListAsync();
            ViewBag.SearchTerm = search;
            return View(catalogs);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddComment(int catalogId, string text)
        {
            var userId = _userManager.GetUserId(User);

            var userBook = await _context.Books
                .FirstOrDefaultAsync(b => b.BookCatalogId == catalogId && b.UserId == userId);

            if (userBook != null)
            {
           
                var alreadyCommented = await _context.Comments
                    .AnyAsync(c => c.BookId == userBook.Id && c.AuthorId == userId);

                if (!alreadyCommented)
                {
                    var comment = new Comment
                    {
                        BookId = userBook.Id,
                        Text = text,
                        AuthorId = userId
                    };
                    _context.Comments.Add(comment);
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var userId = _userManager.GetUserId(User);
            var comment = await _context.Comments
                .FirstOrDefaultAsync(c => c.Id == id && c.AuthorId == userId);

            if (comment != null)
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
