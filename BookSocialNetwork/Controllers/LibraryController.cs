using BookSocialNetwork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookSocialNetwork.Controllers
{
    [Authorize]
    public class LibraryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LibraryController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var myBooks = await _context.Books
                .Include(b => b.BookCatalog) 
                .Where(b => b.UserId == user.Id)
                .ToListAsync();

            ViewBag.IsMyProfile = true;
            ViewBag.UserNickname = user.Nickname ?? user.UserName;
            ViewBag.UserAvatar = user.AvatarUrl;
            ViewBag.UserEmail = user.Email;

            return View(myBooks);
        }

        [AllowAnonymous]
        public async Task<IActionResult> UserProfile(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var currentUserId = _userManager.GetUserId(User);
            if (id == currentUserId) return RedirectToAction(nameof(Index));

            var publicBooks = await _context.Books
                .Include(b => b.BookCatalog)
                .Where(b => b.UserId == id && b.IsPublic)
                .ToListAsync();

            ViewBag.IsMyProfile = false;
            ViewBag.UserNickname = user.Nickname ?? user.UserName;
            ViewBag.UserAvatar = user.AvatarUrl;
            ViewBag.UserEmail = user.Email;

            return View("Index", publicBooks);
        }

        [HttpGet]
        public async Task<IActionResult> Add(string? search)
        {
            var query = _context.BookCatalogs.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.Title.ToLower().Contains(search.ToLower())
                                      || c.Author.ToLower().Contains(search.ToLower()));
            }
            var catalog = await query.ToListAsync();
            return View(catalog);
        }

        [HttpPost]
        public async Task<IActionResult> AddToMyLibrary(int catalogId)
        {
            var userId = _userManager.GetUserId(User);
            var exists = await _context.Books.AnyAsync(b => b.UserId == userId && b.BookCatalogId == catalogId);

            if (!exists)
            {
                var userBook = new Book
                {
                    BookCatalogId = catalogId,
                    UserId = userId,
                    Status = BookStatus.PlanToRead,
                    IsPublic = true
                };
                _context.Books.Add(userBook);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAndAdd(string title, string author, string description)
        {
            var newEntry = new BookCatalog { Title = title, Author = author, Description = description };
            _context.BookCatalogs.Add(newEntry);
            await _context.SaveChangesAsync();

            return await AddToMyLibrary(newEntry.Id);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
            if (book != null) { _context.Books.Remove(book); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, BookStatus newStatus)
        {
            var userId = _userManager.GetUserId(User);
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
            if (book != null) { book.Status = newStatus; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Community()
        {
            var currentUserId = _userManager.GetUserId(User);

            var myCatalogIds = await _context.Books
                .Where(b => b.UserId == currentUserId)
                .Select(b => b.BookCatalogId)
                .ToListAsync();

            
            var matches = await _context.Books
                .Include(b => b.BookCatalog)
                .Where(b => b.UserId != currentUserId && b.IsPublic && myCatalogIds.Contains(b.BookCatalogId))
                .GroupBy(b => b.UserId)
                .Select(g => new CommunityViewModel
                {
                    UserId = g.Key,
                    MatchingBooksCount = g.Count(),
                    CommonTitles = g.Select(x => x.BookCatalog.Title).Distinct().ToList()
                })
                .ToListAsync();

            foreach (var item in matches)
            {
                var user = await _userManager.FindByIdAsync(item.UserId);
                item.Nickname = user?.Nickname ?? "Читатель";
                item.AvatarUrl = user?.AvatarUrl;
            }

            return View(matches.OrderByDescending(x => x.MatchingBooksCount).ToList());
        }

   
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(string nickname, string avatarUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                user.Nickname = nickname; user.AvatarUrl = avatarUrl;
                await _userManager.UpdateAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
