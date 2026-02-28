namespace BookSocialNetwork.Models
{
    public enum BookStatus
    {
        PlanToRead = 0, 
        Reading = 1,    
        Read = 2        
    }

 
    
        public class Book
        {
            public int Id { get; set; }
            public string UserId { get; set; } = string.Empty;

            public int BookCatalogId { get; set; }
            public BookCatalog? BookCatalog { get; set; }

            public BookStatus Status { get; set; }
            public bool IsPublic { get; set; }

            public List<Comment> Comments { get; set; } = new();
        }
    


}
