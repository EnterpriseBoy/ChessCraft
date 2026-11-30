using ChessCraft.Helpers;
using ChessCraft.Interfaces.Services;
using ChessCraft.Models;
using ChessCraft.Models.Entities;
using ChessCraft.Models.ViewModels;
using ChessCraft.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChessCraft.Controllers
{
    public class HomeController : Controller
    {
        private readonly IChessProblemService _chessProblemService;

        public HomeController(IChessProblemService chessProblemService)
        {
            _chessProblemService = chessProblemService;
        }

        public async Task<IActionResult> Index(int? problemId)
        {
            var problems = await _chessProblemService.GetAllProblemsAsync();

            ChessProblemOverview? selectedProblem = null;
            ChessProblem? problemLayout = null;
            List<ChessSolution> solutions = new();

            if (problemId.HasValue)
            {
                selectedProblem = await _chessProblemService.GetProblemAsync(problemId.Value);

                problemLayout = await _chessProblemService.GetProblemLayoutAsync(problemId.Value);

                if (problemLayout != null)
                {
                    solutions = await _chessProblemService.GetSolutionAsync(problemLayout.Id);
                }
            }

            var model = new HomeViewModel
            {
                Problems = problems,
                SelectedProblemId = problemId,
                SelectedProblem = selectedProblem,
                ProblemLayout = problemLayout,
                Solutions = solutions,
                Fen = problemLayout != null
                    ? BoardSetupConverter.ToFen(problemLayout.BoardSetup, problemLayout.SideToMove)
                    : null
            };

            return View(model);
        }
    }
}