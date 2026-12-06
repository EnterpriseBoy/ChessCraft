namespace ChessCraft.Models.ViewModels
{
    public class LichessPuzzleSearchResultViewModel
    {
        public string PuzzleId { get; set; } = string.Empty;
        public int Rating { get; set; }
        public int Popularity { get; set; }
        public int NbPlays { get; set; }
        public string? Themes { get; set; }
        public string? OpeningTags { get; set; }
    }
}