using ChessCraft.Models;
using ChessCraft.Models.ViewModels;

namespace ChessCraft.Interfaces.Services
{
    public interface ILichessPuzzleConverter
    {
        LichessPuzzleImportViewModel Convert(LichessPuzzleCsv puzzle);
    }
}