using ChessCraft.Models.Entities;

namespace ChessCraft.Models.ViewModels
{
    public class HomeViewModel
    {
        public int? SelectedProblemId { get; set; }

        public List<ChessProblemOverview> Problems { get; set; } = new();

        public ChessProblemOverview? SelectedProblem { get; set; }

        public ChessProblem? ProblemLayout { get; set; }

        public List<ChessSolution> Solutions { get; set; } = new();

        public string? Fen { get; set; }
    }
}