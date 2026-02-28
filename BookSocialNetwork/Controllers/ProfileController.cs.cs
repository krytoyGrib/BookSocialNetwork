using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using BookSocialNetwork.Models;

namespace BookSocialNetwork.Controllers
{
    [Authorize] 
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }

        
        [HttpPost]
        public async Task<IActionResult> Update(string nickname, string avatarUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                user.Nickname = nickname;
                user.AvatarUrl = avatarUrl;
                await _userManager.UpdateAsync(user);
            }
            return RedirectToAction("Index", "Library"); 
        }
    }
}
