using SmartChess.Models.Chess.Enums;
using System;
using System.Collections.Generic;

namespace SmartChess.Models.Chess.Pieces
{
    public class King : ChessPiece
    {
        public override PieceType Type => PieceType.King;

        public King(Color color, Position position) : base(color, position)
        {
        }

        public override IEnumerable<Position> GetPossibleMoves(Board board)
        {
            var moves = new List<Position>();

            // Обычные ходы короля
            int[] dx = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dy = { -1, 0, 1, -1, 1, -1, 0, 1 };

            for (int i = 0; i < 8; i++)
            {
                var newPos = new Position(Position.X + dx[i], Position.Y + dy[i]);
                if (IsInBounds(newPos) &&
                    (board[newPos] == null || board[newPos].Color != Color))
                {
                    // Проверяем, что ход не оставляет короля под шахом
                    if (!WouldBeInCheck(newPos, board))
                    {
                        moves.Add(newPos);
                    }
                }
            }

            // Добавляем рокировки
            moves.AddRange(GetCastlingMoves(board));

            return moves;
        }

        private IEnumerable<Position> GetCastlingMoves(Board board)
        {
            var moves = new List<Position>();

            System.Diagnostics.Trace.WriteLine($"=== GET CASTLING MOVES for {Color} king at {Position} ===");
            System.Diagnostics.Trace.WriteLine($"HasMoved: {HasMoved}, IsInCheck: {board.IsInCheck(Color)}");

            if (HasMoved || board.IsInCheck(Color))
            {
                System.Diagnostics.Trace.WriteLine("=== Cannot castle: king has moved or is in check ===");
                return moves;
            }

            int kingRow = Color == Color.White ? 0 : 7;

            System.Diagnostics.Trace.WriteLine($"King row: {kingRow}, Current position: {Position}");
            System.Diagnostics.Trace.WriteLine($"Position.Y = {Position.Y}, Position.X = {Position.X}");

            // Проверяем рокировку только если король на своей начальной позиции
            if (Position.Y != kingRow || Position.X != 4)
            {
                System.Diagnostics.Trace.WriteLine($"=== King not at starting position: expected (4,{kingRow}), got {Position} ===");
                return moves;
            }

            // Длинная рокировка (левая) - король на c
            if (CanCastleQueenside(board, kingRow))
            {
                var queensidePos = new Position(2, kingRow);
                moves.Add(queensidePos);
                System.Diagnostics.Trace.WriteLine($"=== Adding queenside castling to {queensidePos} ===");
            }

            // Короткая рокировка (правая) - король на g
            if (CanCastleKingside(board, kingRow))
            {
                var kingsidePos = new Position(6, kingRow);
                moves.Add(kingsidePos);
                System.Diagnostics.Trace.WriteLine($"=== Adding kingside castling to {kingsidePos} ===");
            }

            System.Diagnostics.Trace.WriteLine($"=== Total castling moves: {moves.Count} ===");
            return moves;
        }
        private bool CanCastleKingside(Board board, int kingRow)
        {
            // Проверяем ладью на h файле
            var kingsideRook = board[7, kingRow] as Rook;
            if (kingsideRook == null || kingsideRook.Color != Color || kingsideRook.HasMoved)
                return false;

            // Проверяем пустые клетки между королем и ладьей
            for (int x = 5; x <= 6; x++)
            {
                if (board[x, kingRow] != null)
                    return false;
            }

            // Проверяем, что клетки, через которые проходит король, не атакованы
            var enemyColor = Color == Color.White ? Color.Black : Color.White;

            // Клетка f (5) не должна быть атакована
            if (board.IsSquareAttacked(new Position(5, kingRow), enemyColor))
                return false;

            // Клетка g (6) не должна быть атакована
            if (board.IsSquareAttacked(new Position(6, kingRow), enemyColor))
                return false;

            return true;
        }

        private bool CanCastleQueenside(Board board, int kingRow)
        {
            System.Diagnostics.Trace.WriteLine($"=== CHECKING QUEENSIDE CASTLING for {Color} at row {kingRow} ===");

            // Проверяем ладью на a файле
            var queensideRook = board[0, kingRow] as Rook;
            if (queensideRook == null)
            {
                System.Diagnostics.Trace.WriteLine("=== FAIL: No rook at a-file ===");
                return false;
            }

            if (queensideRook.Color != Color)
            {
                System.Diagnostics.Trace.WriteLine("=== FAIL: Rook color mismatch ===");
                return false;
            }

            if (queensideRook.HasMoved)
            {
                System.Diagnostics.Trace.WriteLine("=== FAIL: Rook has moved ===");
                return false;
            }

            System.Diagnostics.Trace.WriteLine("=== Rook check passed ===");

            // Проверяем пустые клетки между королем и ладьей
            for (int x = 1; x <= 3; x++)
            {
                var pieceAtPos = board[x, kingRow];
                if (pieceAtPos != null)
                {
                    System.Diagnostics.Trace.WriteLine($"=== FAIL: Cell ({x}, {kingRow}) is occupied by {pieceAtPos.Type} ===");
                    return false;
                }
            }

            System.Diagnostics.Trace.WriteLine("=== Empty squares check passed ===");

            // Проверяем, что клетки, через которые проходит король, не атакованы
            var enemyColor = Color == Color.White ? Color.Black : Color.White;

            // Клетка d (3) не должна быть атакована
            var posD = new Position(3, kingRow);
            if (board.IsSquareAttacked(posD, enemyColor))
            {
                System.Diagnostics.Trace.WriteLine($"=== FAIL: Cell {posD} is attacked ===");
                return false;
            }

            System.Diagnostics.Trace.WriteLine($"=== Cell {posD} is safe ===");

            // Клетка c (2) не должна быть атакована
            var posC = new Position(2, kingRow);
            if (board.IsSquareAttacked(posC, enemyColor))
            {
                System.Diagnostics.Trace.WriteLine($"=== FAIL: Cell {posC} is attacked ===");
                return false;
            }

            System.Diagnostics.Trace.WriteLine($"=== Cell {posC} is safe ===");
            System.Diagnostics.Trace.WriteLine($"=== ALL QUEENSIDE CASTLING CONDITIONS MET ===");

            return true;
        }

        private bool WouldBeInCheck(Position newPosition, Board board)
        {
            var originalPosition = Position;
            var originalPiece = board[newPosition];

            board[newPosition] = this;
            board[originalPosition] = null;
            var tempPosition = Position;
            Position = newPosition;

            bool inCheck = board.IsInCheck(Color);

            board[originalPosition] = this;
            board[newPosition] = originalPiece;
            Position = tempPosition;

            return inCheck;
        }

        public override bool IsValidMove(Position newPosition, Board board)
        {
            return GetPossibleMoves(board).Contains(newPosition);
        }

        public override bool IsAttackingSquare(Position target, Board board)
        {
            int dx = Math.Abs(target.X - Position.X);
            int dy = Math.Abs(target.Y - Position.Y);
            return dx <= 1 && dy <= 1 && (dx != 0 || dy != 0);
        }

        // Переопределяем MoveTo для рокировки
        //public override void MoveTo(Position newPosition)
        //{
        //    // Если это рокировка, HasMoved уже будет true
        //    if (!HasMoved)
        //    {
        //        HasMoved = true;
        //    }
        //    Position = newPosition;
        //}
        public override void MoveTo(Position newPosition, bool isRealMove = false)
        {
            base.MoveTo(newPosition, isRealMove);
        }
    }
}