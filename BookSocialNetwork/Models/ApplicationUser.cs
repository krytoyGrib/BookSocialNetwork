using Microsoft.AspNetCore.Identity;

namespace BookSocialNetwork.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Nickname { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
