namespace ChessCraft.Models
{
    public class LichessPuzzle
    {
        public string PuzzleId { get; set; } = string.Empty;
        public string FEN { get; set; } = string.Empty;
        public string Moves { get; set; } = string.Empty;
        public int Rating { get; set; }
        public int RatingDeviation { get; set; }
        public int Popularity { get; set; }
        public int NbPlays { get; set; }
        public string? Themes { get; set; }
        public string? GameUrl { get; set; }
        public string? OpeningTags { get; set; }
        public string? DailyDate { get; set; }
    }
}