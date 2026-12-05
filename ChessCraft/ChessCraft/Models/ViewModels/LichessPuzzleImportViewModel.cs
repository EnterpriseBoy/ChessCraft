namespace ChessCraft.Models.ViewModels
{
    public class LichessPuzzleImportViewModel
    {
        // Original Lichess puzzle data
        public string PuzzleId { get; set; } = string.Empty;

        public string Fen { get; set; } = string.Empty;

        public string Moves { get; set; } = string.Empty;

        public int Rating { get; set; }

        public int Popularity { get; set; }

        public int NbPlays { get; set; }

        public string Themes { get; set; } = string.Empty;

        public string GameUrl { get; set; } = string.Empty;

        public string? OpeningTags { get; set; }

        // Converted ChessCraft position
        public string BoardSetup { get; set; } = string.Empty;

        public string SideToMove { get; set; } = string.Empty;

        // Editable ChessCraft fields
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Hint { get; set; }

        public string? Level { get; set; }

        public string ProblemType { get; set; } = string.Empty;

        public List<string> SelectedTags { get; set; } = new();

        // Source information retained when imported
        public string? Source { get; set; }

        public string? SourceReference { get; set; }

        public string? SourceUrl { get; set; }

        public int? SourceRating { get; set; }

        public string? SourceThemes { get; set; }

        // Import status
        public bool AlreadyImported { get; set; }
    }
}