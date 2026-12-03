using ChessCraft.Models;

namespace ChessCraft.Interfaces.Services
{
    public interface ILichessPuzzleCsvService
    {
        Task<LichessPuzzleCsv?> GetPuzzleAsync(string puzzleId);
    }
}