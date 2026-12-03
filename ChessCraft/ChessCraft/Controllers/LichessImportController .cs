using ChessCraft.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChessCraft.Controllers
{
    public class LichessImportController : Controller
    {
        private readonly ILichessPuzzleCsvService _lichessPuzzleCsvService;
        private readonly ILichessPuzzleConverter _lichessPuzzleConverter;

        public LichessImportController(
            ILichessPuzzleCsvService lichessPuzzleCsvService,
            ILichessPuzzleConverter lichessPuzzleConverter)
        {
            _lichessPuzzleCsvService = lichessPuzzleCsvService;
            _lichessPuzzleConverter = lichessPuzzleConverter;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string puzzleId)
        {
            if (string.IsNullOrWhiteSpace(puzzleId))
            {
                ViewBag.Error = "Enter a Lichess puzzle ID.";
                return View();
            }

            var puzzle = await _lichessPuzzleCsvService.GetPuzzleAsync(
                puzzleId.Trim());

            if (puzzle == null)
            {
                ViewBag.Error = $"Puzzle '{puzzleId}' was not found.";
                return View();
            }

            try
            {
                var model = _lichessPuzzleConverter.Convert(puzzle);

                return View(model);
            }
            catch (InvalidOperationException ex)
            {
                ViewBag.Error = ex.Message;

                return View();
            }
        }
    }
}