using ChessCraft.Interfaces.Services;
using ChessCraft.Models;
using ChessCraft.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ChessCraft.Services
{
    public class LichessPuzzleService : ILichessPuzzleService
    {
        private readonly ChessCraftContext _context;

        public LichessPuzzleService(ChessCraftContext context)
        {
            _context = context;
        }

        public async Task<LichessPuzzle?> GetPuzzleAsync(string puzzleId)
        {
            return await _context.LichessPuzzles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PuzzleId == puzzleId);
        }

        public async Task<(long Total, List<LichessPuzzleSearchResultViewModel> Puzzles)> SearchAsync(
            int minimumRating,
            int maximumRating,
            string? theme,
            string? openingTag,
            int start,
            int length)
        {
            var query = _context.LichessPuzzles
                .AsNoTracking()
                .Where(x =>
                    x.Rating >= minimumRating &&
                    x.Rating <= maximumRating);

            if (!string.IsNullOrWhiteSpace(theme))
            {
                theme = theme.Trim();

                query = query.Where(x =>
                    x.Themes != null &&
                    (" " + x.Themes + " ").Contains(" " + theme + " "));
            }

            if (!string.IsNullOrWhiteSpace(openingTag))
            {
                openingTag = openingTag.Trim();

                query = query.Where(x =>
                    x.OpeningTags != null &&
                    x.OpeningTags.Contains(openingTag));
            }

            var total = await query.LongCountAsync();

            var puzzles = await query
                .OrderByDescending(x => x.Popularity)
                .ThenBy(x => x.PuzzleId)
                .Skip(start)
                .Take(length)
                .Select(x => new LichessPuzzleSearchResultViewModel
                {
                    PuzzleId = x.PuzzleId,
                    Rating = x.Rating,
                    Popularity = x.Popularity,
                    NbPlays = x.NbPlays,
                    Themes = x.Themes,
                    OpeningTags = x.OpeningTags
                })
                .ToListAsync();

            return (total, puzzles);
        }
    }
}