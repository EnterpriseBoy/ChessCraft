using ChessCraft.Interfaces.Services;
using ChessCraft.Models;
using ChessCraft.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChessCraft.Services
{
    public class ChessProblemService : IChessProblemService
    {
        private readonly ChessCraftContext _context;

        public ChessProblemService(ChessCraftContext context)
        {
            _context = context;
        }

        public async Task<List<ChessProblemOverview>> GetAllProblemsAsync()
        {
            return await _context.ChessProblemOverviews
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<ChessProblemOverview?> GetProblemAsync(int id)
        {
            return await _context.ChessProblemOverviews
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ChessProblem?> GetProblemLayoutAsync(int chessProblemOverviewId)
        {
            return await _context.ChessProblems
                .FirstOrDefaultAsync(x => x.ChessProblemOverviewId == chessProblemOverviewId);
        }

        public async Task<List<ChessSolution>> GetSolutionAsync(int chessProblemId)
        {
            return await _context.ChessSolutions
                .Where(x => x.ChessProblemId == chessProblemId)
                .OrderBy(x => x.MoveOrder)
                .ToListAsync();
        }
    }
}