using ChessCraft.Helpers;
using ChessCraft.Interfaces.Services;
using ChessCraft.Models;
using ChessCraft.Models.Entities;
using ChessCraft.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Playwright;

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
            var model = await BuildHomeViewModel(problemId);

            return View(model);
        }

        public async Task<IActionResult> Print(int problemId)
        {
            var model = await BuildHomeViewModel(problemId);

            if (model.SelectedProblem == null)
            {
                return NotFound();
            }

            return View(model);
        }

        public async Task<IActionResult> PrintProblem(int problemId)
        {
            using var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = true
                });

            var page = await browser.NewPageAsync();

            await page.GotoAsync(
                $"http://localhost:5232/Home/Print?problemId={problemId}",
                new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.NetworkIdle
                });

            //await page.WaitForSelectorAsync(
            //    ".solution-board svg",
            //    new PageWaitForSelectorOptions
            //    {
            //        State = WaitForSelectorState.Visible
            //    });

            var pdf = await page.PdfAsync(
                new PagePdfOptions
                {
                    Format = "A4",
                    PrintBackground = true,
                    PreferCSSPageSize = true,
                    Margin = new Margin
                    {
                        Top = "10mm",
                        Right = "10mm",
                        Bottom = "10mm",
                        Left = "10mm"
                    }
                });

            return File(
                pdf,
                "application/pdf",
                $"ChessCraft-{problemId}.pdf");
        }

        private async Task<HomeViewModel> BuildHomeViewModel(int? problemId)
        {
            var problems = await _chessProblemService.GetAllProblemsAsync();

            ChessProblemOverview? selectedProblem = null;
            ChessProblem? problemLayout = null;
            List<ChessSolution> solutions = new();

            if (problemId.HasValue)
            {
                selectedProblem =
                    await _chessProblemService.GetProblemAsync(problemId.Value);

                problemLayout =
                    await _chessProblemService.GetProblemLayoutAsync(problemId.Value);

                if (problemLayout != null)
                {
                    solutions =
                        await _chessProblemService.GetSolutionAsync(problemLayout.Id);
                }
            }

            return new HomeViewModel
            {
                Problems = problems,
                SelectedProblemId = problemId,
                SelectedProblem = selectedProblem,
                ProblemLayout = problemLayout,
                Solutions = solutions,
                Fen = problemLayout != null
                    ? BoardSetupConverter.ToFen(
                        problemLayout.BoardSetup,
                        problemLayout.SideToMove)
                    : null
            };
        }
    }
}