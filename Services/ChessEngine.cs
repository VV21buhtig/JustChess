// FILE 37: ChessEngine.cs - ПОЛНЫЙ КОД
using SmartChess.Models.Chess;
using SmartChess.Models.Chess.Enums;
using SmartChess.Models.Chess.Pieces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartChess.Services
{
    public class ChessEngine : IChessEngine
    {
        public Board CurrentBoard { get; private set; } = new Board();
        public Color CurrentPlayer { get; private set; } = Color.White;
        public GameState GameState { get; private set; } = GameState.InProgress;

        public void InitializeGame()
        {
            CurrentBoard.InitializeStandardPosition();
            CurrentPlayer = Color.White;
            GameState = GameState.InProgress;
        }

        public async Task<bool> MakeMoveAsync(Position from, Position to)
        {
            System.Diagnostics.Trace.WriteLine($"=== CHESS ENGINE MOVE: {from} -> {to} ===");

            var piece = CurrentBoard[from];
            if (piece == null)
            {
                System.Diagnostics.Trace.WriteLine("=== ERROR: No piece at from position ===");
                return false;
            }

            if (piece.Color != CurrentPlayer)
            {
                System.Diagnostics.Trace.WriteLine($"=== ERROR: Wrong color. Piece: {piece.Color}, Current: {CurrentPlayer} ===");
                return false;
            }

            if (!piece.IsValidMove(to, CurrentBoard))
            {
                System.Diagnostics.Trace.WriteLine("=== ERROR: Invalid move ===");
                return false;
            }

            System.Diagnostics.Trace.WriteLine("=== MOVE VALID - EXECUTING ===");

            // Проверяем, является ли ход рокировкой
            if (piece.Type == PieceType.King && Math.Abs(from.X - to.X) == 2)
            {
                return await PerformCastlingAsync(from, to);
            }

            // Обычный ход
            var capturedPiece = CurrentBoard[to];
            CurrentBoard[to] = piece;
            CurrentBoard[from] = null;
            piece.MoveTo(to, true);

            // Проверяем, не ставит ли ход своего короля под шах
            bool inCheck = CurrentBoard.IsInCheck(piece.Color);
            if (inCheck)
            {
                System.Diagnostics.Trace.WriteLine("=== ERROR: Move puts own king in check ===");
                CurrentBoard[from] = piece;
                CurrentBoard[to] = capturedPiece;
                piece.MoveTo(from);
                return false;
            }

            // Меняем игрока
            Color playerWhoJustMoved = CurrentPlayer;
            CurrentPlayer = CurrentPlayer == Color.White ? Color.Black : Color.White;
            System.Diagnostics.Trace.WriteLine($"=== MOVE SUCCESS! Previous player: {playerWhoJustMoved}, New player: {CurrentPlayer} ===");

            // Обновление состояния игры
            UpdateGameState();

            return true;
        }

        private void UpdateGameState()
        {
            if (CurrentBoard.IsCheckmate(CurrentPlayer))
            {
                GameState = GameState.Checkmate;
                System.Diagnostics.Trace.WriteLine($"=== CHECKMATE! Winner: {(CurrentPlayer == Color.White ? "Black" : "White")} ===");
            }
            else if (CurrentBoard.IsStalemate(CurrentPlayer))
            {
                GameState = GameState.Stalemate;
                System.Diagnostics.Trace.WriteLine("=== STALEMATE! Draw ===");
            }
            else if (CurrentBoard.IsInCheck(CurrentPlayer))
            {
                GameState = GameState.Check;
                System.Diagnostics.Trace.WriteLine($"=== CHECK! {CurrentPlayer} king in check ===");
            }
            else
            {
                GameState = GameState.InProgress;
            }
        }

        private async Task<bool> PerformCastlingAsync(Position kingFrom, Position kingTo)
        {
            System.Diagnostics.Trace.WriteLine($"=== PERFORMING CASTLING: {kingFrom} -> {kingTo} ===");

            var king = CurrentBoard[kingFrom] as King;
            if (king == null) return false;

            int kingRow = king.Color == Color.White ? 0 : 7;
            Position rookFrom, rookTo;

            if (kingTo.X == 6) // Короткая рокировка (правая)
            {
                rookFrom = new Position(7, kingRow);
                rookTo = new Position(5, kingRow);
            }
            else if (kingTo.X == 2) // Длинная рокировка (левая)
            {
                rookFrom = new Position(0, kingRow);
                rookTo = new Position(3, kingRow);
            }
            else
            {
                System.Diagnostics.Trace.WriteLine($"=== ERROR: Invalid castling move to {kingTo} ===");
                return false;
            }

            // Выполняем рокировку
            CurrentBoard.PerformCastling(kingFrom, kingTo, rookFrom, rookTo);

            // Меняем игрока
            Color playerWhoJustMoved = CurrentPlayer;
            CurrentPlayer = CurrentPlayer == Color.White ? Color.Black : Color.White;
            System.Diagnostics.Trace.WriteLine($"=== CASTLING SUCCESS! Previous player: {playerWhoJustMoved}, New player: {CurrentPlayer} ===");

            // Обновление состояния игры
            UpdateGameState();

            return true;
        }

        public async Task<List<Position>> GetPossibleMovesAsync(Position position)
        {
            var piece = CurrentBoard[position];
            if (piece == null || piece.Color != CurrentPlayer)
            {
                return new List<Position>();
            }

            var possibleMoves = piece.GetPossibleMoves(CurrentBoard);
            var filteredMoves = new List<Position>();

            foreach (var move in possibleMoves)
            {
                // Для рокировки проверяем особые условия
                if (piece.Type == PieceType.King && Math.Abs(position.X - move.X) == 2)
                {
                    if (!CurrentBoard.IsInCheck(CurrentPlayer))
                    {
                        int kingRow = piece.Color == Color.White ? 0 : 7;

                        if (move.X == 6) // Короткая рокировка
                        {
                            if (CurrentBoard[5, kingRow] == null && CurrentBoard[6, kingRow] == null)
                            {
                                filteredMoves.Add(move);
                            }
                        }
                        else if (move.X == 2) // Длинная рокировка
                        {
                            if (CurrentBoard[1, kingRow] == null &&
                                CurrentBoard[2, kingRow] == null &&
                                CurrentBoard[3, kingRow] == null)
                            {
                                filteredMoves.Add(move);
                            }
                        }
                    }
                }
                else
                {
                    var capturedPiece = CurrentBoard[move];
                    CurrentBoard[move] = piece;
                    CurrentBoard[piece.Position] = null;
                    piece.MoveTo(move);

                    if (!CurrentBoard.IsInCheck(CurrentPlayer))
                    {
                        filteredMoves.Add(move);
                    }

                    CurrentBoard[piece.Position] = piece;
                    piece.MoveTo(position);
                    CurrentBoard[move] = capturedPiece;
                }
            }

            return filteredMoves;
        }

        public async Task<GameState> GetGameStateAsync()
        {
            return GameState;
        }

        public async Task<Board> GetCurrentBoardStateAsync()
        {
            return CurrentBoard;
        }
    }
}