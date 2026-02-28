namespace BookSocialNetwork.Models
{
    public class CommunityViewModel
    {
        public string UserId { get; set; }
        public string Nickname { get; set; }
        public string AvatarUrl { get; set; }
        public int MatchingBooksCount { get; set; }
        public List<string> CommonTitles { get; set; }
    }
}
