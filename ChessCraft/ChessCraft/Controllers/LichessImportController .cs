using ChessCraft.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChessCraft.Controllers
{
    public class LichessImportController : Controller
    {
        private readonly ILichessPuzzleCsvService _lichessPuzzleCsvService;
        private readonly ILichessPuzzleConverter _lichessPuzzleConverter;
        private readonly ILichessPuzzleService _lichessPuzzleService;

        public LichessImportController(ILichessPuzzleCsvService lichessPuzzleCsvService, ILichessPuzzleConverter lichessPuzzleConverter, ILichessPuzzleService lichessPuzzleService)
        {
            _lichessPuzzleCsvService = lichessPuzzleCsvService;
            _lichessPuzzleConverter = lichessPuzzleConverter;
            _lichessPuzzleService = lichessPuzzleService;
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

            var puzzle = await _lichessPuzzleCsvService.GetPuzzleAsync(puzzleId.Trim());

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

        [HttpGet]
        public async Task<IActionResult> Search(int minimumRating = 1000, int maximumRating = 1400, string? theme = null, string? openingTag = null, int start = 0, int length = 25, int draw = 1)
        {
            if (start < 0)
            {
                start = 0;
            }

            if (length <= 0 || length > 100)
            {
                length = 25;
            }

            if (minimumRating > maximumRating)
            {
                (minimumRating, maximumRating) = (maximumRating, minimumRating);
            }

            var result = await _lichessPuzzleService.SearchAsync(minimumRating, maximumRating, theme, openingTag, start, length);

            return Json(new
            {
                draw,
                recordsTotal = result.Total,
                recordsFiltered = result.Total,
                data = result.Puzzles
            });
        }
        [HttpGet]
        public async Task<IActionResult> Preview(string puzzleId)
        {
            if (string.IsNullOrWhiteSpace(puzzleId))
            {
                return BadRequest();
            }

            var puzzle = await _lichessPuzzleService.GetPuzzleAsync(puzzleId.Trim());

            if (puzzle == null)
            {
                return NotFound();
            }

            return Json(new
            {
                puzzleId = puzzle.PuzzleId,
                fen = puzzle.FEN,
                rating = puzzle.Rating,
                popularity = puzzle.Popularity,
                nbPlays = puzzle.NbPlays,
                themes = puzzle.Themes,
                openingTags = puzzle.OpeningTags,
                gameUrl = puzzle.GameUrl
            });
        }
    }
}