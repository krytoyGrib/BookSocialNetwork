using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookSocialNetwork.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public string AuthorId { get; set; }
        public ApplicationUser Author { get; set; }

        public int BookId { get; set; }

        public int Likes { get; set; }
        public int Dislikes { get; set; }
        public List<string> VotedUserIds { get; set; } = new List<string>();
    }
}
