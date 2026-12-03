using ChessCraft.Interfaces.Services;
using ChessCraft.Models;
using ChessCraft.Models.ViewModels;

namespace ChessCraft.Services
{
    public class LichessPuzzleConverter : ILichessPuzzleConverter
    {
        public LichessPuzzleImportViewModel Convert(LichessPuzzleCsv puzzle)
        {
            if (puzzle == null)
            {
                throw new ArgumentNullException(nameof(puzzle));
            }

            if (string.IsNullOrWhiteSpace(puzzle.FEN))
            {
                throw new InvalidOperationException(
                    $"Lichess puzzle {puzzle.PuzzleId} does not contain a FEN.");
            }

            var moves = puzzle.Moves
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (moves.Length < 2)
            {
                throw new InvalidOperationException(
                    $"Lichess puzzle {puzzle.PuzzleId} does not contain enough moves.");
            }

            var board = ParseFen(puzzle.FEN);

            var fenSideToMove = GetFenSideToMove(puzzle.FEN);

            // The first Lichess move creates the actual puzzle position.
            var triggerMove = moves[0];

            ApplyUciMove(board, triggerMove, fenSideToMove);

            var puzzleSideToMove = GetOppositeSide(fenSideToMove);

            // The first move is the trigger move, so only the remaining
            // moves form the actual puzzle solution.
            var solutionMoves = moves
                .Skip(1)
                .ToArray();

            return new LichessPuzzleImportViewModel
            {
                // Original Lichess data
                PuzzleId = puzzle.PuzzleId,
                Fen = puzzle.FEN,
                Moves = string.Join(" ", solutionMoves),

                Rating = puzzle.Rating,
                Popularity = puzzle.Popularity,
                NbPlays = puzzle.NbPlays,
                Themes = puzzle.Themes,
                GameUrl = puzzle.GameUrl,
                OpeningTags = puzzle.OpeningTags,

                // Converted ChessCraft position
                BoardSetup = ConvertBoardToChessCraft(board),
                SideToMove = puzzleSideToMove,

                // ChessCraft metadata
                Title = GetTitle(puzzle),
                Description = GetDescription(puzzle, puzzleSideToMove),
                Hint = null,
                Level = GetLevel(puzzle.Rating),
                ProblemType = GetProblemType(puzzle.Themes),

                // Source information
                Source = "Lichess",
                SourceReference = puzzle.PuzzleId,
                SourceUrl = puzzle.GameUrl,
                SourceRating = puzzle.Rating,
                SourceThemes = puzzle.Themes,

                AlreadyImported = false
            };
        }

        private static Dictionary<string, string> ParseFen(string fen)
        {
            var board = new Dictionary<string, string>();

            var fenParts = fen.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            if (fenParts.Length == 0)
            {
                throw new InvalidOperationException("Invalid FEN.");
            }

            var ranks = fenParts[0].Split('/');

            if (ranks.Length != 8)
            {
                throw new InvalidOperationException(
                    "Invalid FEN board position.");
            }

            for (var rankIndex = 0; rankIndex < 8; rankIndex++)
            {
                var rank = 8 - rankIndex;
                var fileIndex = 0;

                foreach (var character in ranks[rankIndex])
                {
                    if (char.IsDigit(character))
                    {
                        fileIndex += character - '0';
                        continue;
                    }

                    if (fileIndex > 7)
                    {
                        throw new InvalidOperationException(
                            "Invalid FEN board position.");
                    }

                    var file = (char)('a' + fileIndex);
                    var square = $"{file}{rank}";

                    board[square] = ConvertFenPiece(character);

                    fileIndex++;
                }

                if (fileIndex != 8)
                {
                    throw new InvalidOperationException(
                        "Invalid FEN board position.");
                }
            }

            return board;
        }

        private static string ConvertFenPiece(char piece)
        {
            return piece switch
            {
                'K' => "WK",
                'Q' => "WQ",
                'R' => "WR",
                'B' => "WB",
                'N' => "WN",
                'P' => "WP",

                'k' => "BK",
                'q' => "BQ",
                'r' => "BR",
                'b' => "BB",
                'n' => "BN",
                'p' => "BP",

                _ => throw new InvalidOperationException(
                    $"Unsupported FEN piece '{piece}'.")
            };
        }

        private static string GetFenSideToMove(string fen)
        {
            var fenParts = fen.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            if (fenParts.Length < 2)
            {
                throw new InvalidOperationException(
                    "The FEN does not contain side-to-move information.");
            }

            return fenParts[1].ToLowerInvariant() switch
            {
                "w" => "W",
                "b" => "B",

                _ => throw new InvalidOperationException(
                    $"Invalid FEN side to move '{fenParts[1]}'.")
            };
        }

        private static string GetOppositeSide(string side)
        {
            return side switch
            {
                "W" => "B",
                "B" => "W",

                _ => throw new InvalidOperationException(
                    $"Invalid chess side '{side}'.")
            };
        }

        private static void ApplyUciMove(
            Dictionary<string, string> board,
            string move,
            string side)
        {
            if (string.IsNullOrWhiteSpace(move) || move.Length < 4)
            {
                throw new InvalidOperationException(
                    $"Invalid UCI move '{move}'.");
            }

            var fromSquare = move[..2];
            var toSquare = move.Substring(2, 2);

            if (!board.TryGetValue(fromSquare, out var piece))
            {
                throw new InvalidOperationException(
                    $"No piece exists on {fromSquare} for move {move}.");
            }

            if (!piece.StartsWith(side, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"The piece on {fromSquare} does not belong to side {side}.");
            }

            board.Remove(fromSquare);

            // If the destination contains a piece, replacing the value
            // automatically handles a normal capture.
            board[toSquare] = piece;

            // UCI promotion:
            // e7e8q
            if (move.Length == 5)
            {
                var promotionPiece = move[4];

                board[toSquare] =
                    GetPromotionPiece(side, promotionPiece);
            }

            HandleCastling(
                board,
                piece,
                fromSquare,
                toSquare);
        }

        private static string GetPromotionPiece(
            string side,
            char promotionPiece)
        {
            var piece = char.ToLowerInvariant(promotionPiece) switch
            {
                'q' => "Q",
                'r' => "R",
                'b' => "B",
                'n' => "N",

                _ => throw new InvalidOperationException(
                    $"Unsupported promotion piece '{promotionPiece}'.")
            };

            return side + piece;
        }

        private static void HandleCastling(
            Dictionary<string, string> board,
            string piece,
            string fromSquare,
            string toSquare)
        {
            if (piece == "WK" &&
                fromSquare == "e1" &&
                toSquare == "g1")
            {
                MoveRook(board, "h1", "f1");
            }
            else if (piece == "WK" &&
                     fromSquare == "e1" &&
                     toSquare == "c1")
            {
                MoveRook(board, "a1", "d1");
            }
            else if (piece == "BK" &&
                     fromSquare == "e8" &&
                     toSquare == "g8")
            {
                MoveRook(board, "h8", "f8");
            }
            else if (piece == "BK" &&
                     fromSquare == "e8" &&
                     toSquare == "c8")
            {
                MoveRook(board, "a8", "d8");
            }
        }

        private static void MoveRook(
            Dictionary<string, string> board,
            string fromSquare,
            string toSquare)
        {
            if (!board.TryGetValue(fromSquare, out var rook))
            {
                throw new InvalidOperationException(
                    $"Unable to castle because no rook exists on {fromSquare}.");
            }

            board.Remove(fromSquare);
            board[toSquare] = rook;
        }

        private static string ConvertBoardToChessCraft(
            Dictionary<string, string> board)
        {
            return string.Join(",",
                board
                    .OrderBy(x => GetPieceSortOrder(x.Value))
                    .ThenBy(x => x.Key)
                    .Select(x => $"{x.Value}={x.Key}"));
        }

        private static int GetPieceSortOrder(string piece)
        {
            return piece switch
            {
                "WK" => 1,
                "WQ" => 2,
                "WR" => 3,
                "WB" => 4,
                "WN" => 5,
                "WP" => 6,

                "BK" => 7,
                "BQ" => 8,
                "BR" => 9,
                "BB" => 10,
                "BN" => 11,
                "BP" => 12,

                _ => 99
            };
        }

        private static string GetTitle(
            LichessPuzzleCsv puzzle)
        {
            if (ContainsTheme(puzzle.Themes, "mateIn1"))
            {
                return "Mate in 1";
            }

            if (ContainsTheme(puzzle.Themes, "mateIn2"))
            {
                return "Mate in 2";
            }

            if (ContainsTheme(puzzle.Themes, "mateIn3"))
            {
                return "Mate in 3";
            }

            if (ContainsTheme(puzzle.Themes, "mate"))
            {
                return "Checkmate";
            }

            return $"Lichess Puzzle {puzzle.PuzzleId}";
        }

        private static string GetDescription(
            LichessPuzzleCsv puzzle,
            string sideToMove)
        {
            var side = sideToMove == "W"
                ? "White"
                : "Black";

            if (ContainsTheme(puzzle.Themes, "mateIn1"))
            {
                return $"{side} to move and checkmate.";
            }

            return $"{side} to move.";
        }

        private static string GetLevel(int rating)
        {
            if (rating < 1200)
            {
                return "Beginner";
            }

            if (rating < 1600)
            {
                return "Intermediate";
            }

            if (rating < 2000)
            {
                return "Advanced";
            }

            return "Expert";
        }

        private static string GetProblemType(string themes)
        {
            if (ContainsTheme(themes, "mateIn1"))
            {
                return "Mate in 1";
            }

            if (ContainsTheme(themes, "mateIn2"))
            {
                return "Mate in 2";
            }

            if (ContainsTheme(themes, "mateIn3"))
            {
                return "Mate in 3";
            }

            if (ContainsTheme(themes, "mate"))
            {
                return "Checkmate";
            }

            if (ContainsTheme(themes, "advantage"))
            {
                return "Advantage";
            }

            if (ContainsTheme(themes, "crushing"))
            {
                return "Crushing";
            }

            return "Puzzle";
        }

        private static bool ContainsTheme(
            string themes,
            string theme)
        {
            return themes
                .Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries)
                .Contains(
                    theme,
                    StringComparer.OrdinalIgnoreCase);
        }
    }
}