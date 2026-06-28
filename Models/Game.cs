namespace GamesCatalog.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Studio { get; set; }
        public string Style { get; set; }
        public int ReleaseYear { get; set; }
        public bool IsSinglePlayer { get; set; }
        public int CopiesSold { get; set; }
    }
}