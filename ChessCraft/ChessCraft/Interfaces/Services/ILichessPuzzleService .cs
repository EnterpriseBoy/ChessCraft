using ChessCraft.Models;
using ChessCraft.Models.Entities;
using ChessCraft.Models.ViewModels;

namespace ChessCraft.Interfaces.Services
{
    public interface ILichessPuzzleService
    {
        Task<LichessPuzzle?> GetPuzzleAsync(string puzzleId);

        Task<(long Total, List<LichessPuzzleSearchResultViewModel> Puzzles)> SearchAsync(int minimumRating,int maximumRating,string? theme,string? openingTag,int start,int length);
    }
}