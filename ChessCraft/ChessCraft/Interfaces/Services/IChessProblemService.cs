using ChessCraft.Models;
using ChessCraft.Models.Entities;

namespace ChessCraft.Interfaces.Services
{
    public interface IChessProblemService
    {
        Task<List<ChessProblemOverview>> GetAllProblemsAsync();

        Task<ChessProblemOverview?> GetProblemAsync(int id);

        Task<ChessProblem?> GetProblemLayoutAsync(int chessProblemOverviewId);

        Task<List<ChessSolution>> GetSolutionAsync(int chessProblemId);
    }
}