using System.Collections.Generic;

namespace BookSocialNetwork.Models
{
    public class BookCatalog
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
