using System.Text;

namespace ChessCraft.Helpers
{
    public static class BoardSetupConverter
    {
        public static string ToFen(string boardSetup, string sideToMove)
        {
            var board = new char?[8, 8];

            if (!string.IsNullOrWhiteSpace(boardSetup))
            {
                var pieces = boardSetup.Split(',', StringSplitOptions.RemoveEmptyEntries);

                foreach (var piece in pieces)
                {
                    var parts = piece.Trim().Split('=');

                    if (parts.Length != 2)
                        continue;

                    var pieceCode = parts[0].Trim();
                    var square = parts[1].Trim().ToLower();

                    if (pieceCode.Length != 2 || square.Length != 2)
                        continue;

                    var chessPiece = GetFenPiece(pieceCode);

                    if (chessPiece == null)
                        continue;

                    var file = square[0] - 'a';
                    var rank = 8 - (square[1] - '0');

                    if (file < 0 || file > 7 || rank < 0 || rank > 7)
                        continue;

                    board[rank, file] = chessPiece.Value;
                }
            }

            var fen = new StringBuilder();

            for (var rank = 0; rank < 8; rank++)
            {
                var emptySquares = 0;

                for (var file = 0; file < 8; file++)
                {
                    if (board[rank, file] == null)
                    {
                        emptySquares++;
                    }
                    else
                    {
                        if (emptySquares > 0)
                        {
                            fen.Append(emptySquares);
                            emptySquares = 0;
                        }

                        fen.Append(board[rank, file]);
                    }
                }

                if (emptySquares > 0)
                    fen.Append(emptySquares);

                if (rank < 7)
                    fen.Append('/');
            }

            var activeColour = sideToMove.Equals("B", StringComparison.OrdinalIgnoreCase)
                ? "b"
                : "w";

            return $"{fen} {activeColour} - - 0 1";
        }

        private static char? GetFenPiece(string pieceCode)
        {
            if (pieceCode.Length != 2)
                return null;

            var colour = char.ToUpper(pieceCode[0]);
            var piece = char.ToUpper(pieceCode[1]);

            if (colour != 'W' && colour != 'B')
                return null;

            if ("KQRBNP".IndexOf(piece) == -1)
                return null;

            return colour == 'W'
                ? piece
                : char.ToLower(piece);
        }
    }
}