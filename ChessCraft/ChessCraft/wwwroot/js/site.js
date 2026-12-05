import { Chessboard } from "https://cdn.jsdelivr.net/npm/cm-chessboard@8/src/Chessboard.js";

import {
    Arrows,
    ARROW_TYPE
} from "https://cdn.jsdelivr.net/npm/cm-chessboard@8/src/extensions/arrows/Arrows.js";

const chessCraftDataElement =
    document.getElementById("chesscraft-data");

if (chessCraftDataElement) {

    const chessCraftData =
        JSON.parse(chessCraftDataElement.textContent);

    const initialFen =
        chessCraftData.fen;

    const solutionMoves =
        chessCraftData.solutions ?? [];

    initialiseChessCraft(
        initialFen,
        solutionMoves
    );

}

const lichessPreviewDataElement = document.getElementById("lichess-preview-data");
const puzzlePreviewModal = document.getElementById("puzzlePreviewModal");

let lichessPreviewBoard = null;

if (lichessPreviewDataElement &&
    puzzlePreviewModal) {

    const previewData =
        JSON.parse(lichessPreviewDataElement.textContent);

    puzzlePreviewModal.addEventListener(
        "shown.bs.modal",
        function () {

            const previewBoardElement =
                document.getElementById("previewBoard");

            if (!previewBoardElement ||
                !previewData.fen) {
                return;
            }

            if (lichessPreviewBoard) {

                lichessPreviewBoard.destroy();

                lichessPreviewBoard = null;

            }

            lichessPreviewBoard =
                new Chessboard(
                    previewBoardElement,
                    {
                        position: previewData.fen,

                        assetsUrl:
                            "https://cdn.jsdelivr.net/npm/cm-chessboard@8/assets/"
                    }
                );

        });

}


function initialiseChessCraft(
    initialFen,
    solutionMoves
) {

    const mainBoardElement =
        document.getElementById("chessboard");

    if (!mainBoardElement ||
        !initialFen) {
        return;
    }

    new Chessboard(
        mainBoardElement,
        {
            position: initialFen,
            assetsUrl: "https://cdn.jsdelivr.net/npm/cm-chessboard@8/assets/"
        }
    );

    let solutionBoardsCreated = false;

    const showSolutionButton =
        document.getElementById("btnShowSolution");

    showSolutionButton
        ?.addEventListener("click", function () {

            const solutionSection =
                document.getElementById("solutionSection");

            if (!solutionSection) {
                return;
            }

            const isHidden =
                solutionSection.style.display === "none";

            if (isHidden) {

                solutionSection.style.display = "block";

                this.textContent =
                    "Hide Solution";

                if (!solutionBoardsCreated) {

                    createSolutionBoards(
                        initialFen,
                        solutionMoves
                    );

                    solutionBoardsCreated = true;

                }

            }
            else {

                solutionSection.style.display = "none";

                this.textContent =
                    "Show Solution";

            }

        });

}

function createSolutionBoards(
    initialFen,
    solutionMoves
) {

    let currentFen =
        initialFen;

    solutionMoves.forEach(
        (move, index) => {

            const boardElement =
                document.getElementById(
                    `solutionBoard-${index}`
                );

            if (!boardElement) {
                return;
            }

            const solutionBoard =
                new Chessboard(
                    boardElement,
                    {
                        position: currentFen,

                        assetsUrl:
                            "https://cdn.jsdelivr.net/npm/cm-chessboard@8/assets/",

                        extensions: [
                            {
                                class: Arrows
                            }
                        ]
                    }
                );

            solutionBoard.addArrow(
                ARROW_TYPE.success,
                move.FromSquare.toLowerCase(),
                move.ToSquare.toLowerCase()
            );

            currentFen =
                applyMoveToFen(
                    currentFen,
                    move.FromSquare,
                    move.ToSquare,
                    move.Move
                );

        });

}

function applyMoveToFen(
    fen,
    fromSquare,
    toSquare,
    notation
) {

    const fenParts =
        fen.split(" ");

    const board =
        fenToBoard(fenParts[0]);

    const from =
        squareToIndexes(fromSquare);

    const to =
        squareToIndexes(toSquare);

    if (!from || !to) {
        return fen;
    }

    const movingPiece =
        board[from.rank][from.file];

    if (!movingPiece) {
        return fen;
    }

    applyCastlingIfRequired(
        board,
        from,
        to,
        movingPiece
    );

    applyEnPassantIfRequired(
        board,
        from,
        to,
        movingPiece
    );

    board[from.rank][from.file] =
        null;

    board[to.rank][to.file] =
        movingPiece;

    applyPromotionIfRequired(
        board,
        to,
        movingPiece,
        notation
    );

    fenParts[0] =
        boardToFen(board);

    fenParts[1] =
        fenParts[1] === "w"
            ? "b"
            : "w";

    fenParts[2] = "-";
    fenParts[3] = "-";

    return fenParts.join(" ");

}

function applyCastlingIfRequired(
    board,
    from,
    to,
    movingPiece
) {

    if (movingPiece.toLowerCase() !== "k") {
        return;
    }

    const fileDifference =
        to.file - from.file;

    if (Math.abs(fileDifference) !== 2) {
        return;
    }

    const rookFromFile =
        fileDifference > 0
            ? 7
            : 0;

    const rookToFile =
        fileDifference > 0
            ? 5
            : 3;

    const rook =
        board[from.rank][rookFromFile];

    board[from.rank][rookFromFile] =
        null;

    board[from.rank][rookToFile] =
        rook;

}

function applyEnPassantIfRequired(
    board,
    from,
    to,
    movingPiece
) {

    if (movingPiece.toLowerCase() !== "p") {
        return;
    }

    if (from.file === to.file) {
        return;
    }

    if (board[to.rank][to.file] != null) {
        return;
    }

    board[from.rank][to.file] =
        null;

}

function applyPromotionIfRequired(
    board,
    to,
    movingPiece,
    notation
) {

    if (!movingPiece ||
        movingPiece.toLowerCase() !== "p") {
        return;
    }

    if (to.rank !== 0 &&
        to.rank !== 7) {
        return;
    }

    const promotionMatch =
        notation?.match(/=([QRBN])/i);

    if (!promotionMatch) {
        return;
    }

    const promotionPiece =
        promotionMatch[1];

    board[to.rank][to.file] =
        movingPiece === "P"
            ? promotionPiece.toUpperCase()
            : promotionPiece.toLowerCase();

}

function fenToBoard(piecePlacement) {

    const board = [];

    const ranks =
        piecePlacement.split("/");

    ranks.forEach(rankText => {

        const rank = [];

        for (const character of rankText) {

            if (/\d/.test(character)) {

                const emptyCount =
                    Number.parseInt(character);

                for (
                    let index = 0;
                    index < emptyCount;
                    index++
                ) {
                    rank.push(null);
                }

            }
            else {

                rank.push(character);

            }

        }

        board.push(rank);

    });

    return board;

}

function boardToFen(board) {

    return board
        .map(rank => {

            let rankText = "";
            let emptyCount = 0;

            rank.forEach(piece => {

                if (piece == null) {

                    emptyCount++;
                    return;

                }

                if (emptyCount > 0) {

                    rankText += emptyCount;
                    emptyCount = 0;

                }

                rankText += piece;

            });

            if (emptyCount > 0) {
                rankText += emptyCount;
            }

            return rankText;

        })
        .join("/");

}

function squareToIndexes(square) {

    if (!square ||
        !/^[a-h][1-8]$/i.test(square)) {
        return null;
    }

    const normalizedSquare =
        square.toLowerCase();

    return {

        file:
            normalizedSquare.charCodeAt(0) -
            "a".charCodeAt(0),

        rank:
            8 -
            Number.parseInt(normalizedSquare[1])

    };

}