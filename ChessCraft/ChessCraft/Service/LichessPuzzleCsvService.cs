using ChessCraft.Interfaces.Services;
using ChessCraft.Models;

namespace ChessCraft.Services
{
    public class LichessPuzzleCsvService : ILichessPuzzleCsvService
    {
        private readonly IConfiguration _configuration;

        public LichessPuzzleCsvService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<LichessPuzzleCsv?> GetPuzzleAsync(string puzzleId)
        {
            if (string.IsNullOrWhiteSpace(puzzleId))
            {
                return null;
            }

            var filePath = _configuration["Lichess:PuzzleFilePath"];

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new InvalidOperationException(
                    "Lichess:PuzzleFilePath has not been configured.");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The Lichess puzzle CSV file could not be found.",
                    filePath);
            }

            using var reader = new StreamReader(filePath);

            // Skip header
            await reader.ReadLineAsync();

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var puzzle = ParseLine(line);

                if (puzzle == null)
                {
                    continue;
                }

                if (string.Equals(
                    puzzle.PuzzleId,
                    puzzleId,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return puzzle;
                }
            }

            return null;
        }

        private static LichessPuzzleCsv? ParseLine(string line)
        {
            var columns = line.Split(',');

            if (columns.Length < 10)
            {
                return null;
            }

            return new LichessPuzzleCsv
            {
                PuzzleId = columns[0].Trim(),
                FEN = columns[1].Trim(),
                Moves = columns[2].Trim(),

                Rating = ParseInt(columns[3]),
                RatingDeviation = ParseInt(columns[4]),
                Popularity = ParseInt(columns[5]),
                NbPlays = ParseInt(columns[6]),

                Themes = columns[7].Trim(),
                GameUrl = columns[8].Trim(),

                OpeningTags = string.IsNullOrWhiteSpace(columns[9])
                    ? null
                    : columns[9].Trim(),

                DailyDate = columns.Length > 10
                    ? ParseDate(columns[10])
                    : null
            };
        }

        private static int ParseInt(string value)
        {
            return int.TryParse(value, out var result)
                ? result
                : 0;
        }

        private static DateTime? ParseDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return DateTime.TryParse(value, out var result)
                ? result
                : null;
        }
    }
}