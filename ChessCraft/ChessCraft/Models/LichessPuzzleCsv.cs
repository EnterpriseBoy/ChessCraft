namespace ChessCraft.Models
{
    public class LichessPuzzleCsv
    {
        public string PuzzleId { get; set; } = string.Empty;

        public string FEN { get; set; } = string.Empty;

        public string Moves { get; set; } = string.Empty;

        public int Rating { get; set; }

        public int RatingDeviation { get; set; }

        public int Popularity { get; set; }

        public int NbPlays { get; set; }

        public string Themes { get; set; } = string.Empty;

        public string GameUrl { get; set; } = string.Empty;

        public string? OpeningTags { get; set; }

        public DateTime? DailyDate { get; set; }
    }
}