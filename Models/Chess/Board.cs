using SmartChess.Models.Chess.Enums;
using SmartChess.Models.Chess.Pieces;
using System;
using System.Linq;

namespace SmartChess.Models.Chess
{
    public class Board
    {
        private readonly ChessPiece?[,] _squares = new ChessPiece?[8, 8];

        public ChessPiece? this[Position pos]
        {
            get => _squares[pos.X, pos.Y];
            set => _squares[pos.X, pos.Y] = value;
        }

        public ChessPiece? this[int x, int y]
        {
            get => _squares[x, y];
            set => _squares[x, y] = value;
        }

        public void InitializeStandardPosition()
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    _squares[x, y] = null;
                }
            }

            for (int x = 0; x < 8; x++)
            {
                _squares[x, 1] = new Pawn(Color.White, new Position(x, 1));
                _squares[x, 6] = new Pawn(Color.Black, new Position(x, 6));
            }

            _squares[0, 0] = new Rook(Color.White, new Position(0, 0));
            _squares[1, 0] = new Knight(Color.White, new Position(1, 0));
            _squares[2, 0] = new Bishop(Color.White, new Position(2, 0));
            _squares[3, 0] = new Queen(Color.White, new Position(3, 0));
            _squares[4, 0] = new King(Color.White, new Position(4, 0));
            _squares[5, 0] = new Bishop(Color.White, new Position(5, 0));
            _squares[6, 0] = new Knight(Color.White, new Position(6, 0));
            _squares[7, 0] = new Rook(Color.White, new Position(7, 0));

            _squares[0, 7] = new Rook(Color.Black, new Position(0, 7));
            _squares[1, 7] = new Knight(Color.Black, new Position(1, 7));
            _squares[2, 7] = new Bishop(Color.Black, new Position(2, 7));
            _squares[3, 7] = new Queen(Color.Black, new Position(3, 7));
            _squares[4, 7] = new King(Color.Black, new Position(4, 7));
            _squares[5, 7] = new Bishop(Color.Black, new Position(5, 7));
            _squares[6, 7] = new Knight(Color.Black, new Position(6, 7));
            _squares[7, 7] = new Rook(Color.Black, new Position(7, 7));
        }

        // Метод проверки атаки на клетку
        public bool IsSquareAttacked(Position position, Color attackerColor)
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece != null && piece.Color == attackerColor)
                    {
                        // Для короля проверяем атаку по-особому (он бьет только соседние клетки)
                        if (piece.Type == PieceType.King)
                        {
                            var dx = Math.Abs(position.X - x);
                            var dy = Math.Abs(position.Y - y);
                            if (dx <= 1 && dy <= 1 && !(dx == 0 && dy == 0))
                            {
                                return true;
                            }
                        }
                        else if (piece.IsAttackingSquare(position, this))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool IsInCheck(Color color)
        {
            Position kingPos = default;
            bool found = false;
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece is King king && king.Color == color)
                    {
                        kingPos = new Position(x, y);
                        found = true;
                        break;
                    }
                }
                if (found) break;
            }
            if (!found) return false;

            // Используем новый метод IsSquareAttacked
            return IsSquareAttacked(kingPos, color == Color.White ? Color.Black : Color.White);
        }

        public bool IsCheckmate(Color color)
        {
            if (!IsInCheck(color)) return false;

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece != null && piece.Color == color)
                    {
                        var originalPosition = piece.Position;
                        var possibleMoves = piece.GetPossibleMoves(this);

                        foreach (var move in possibleMoves)
                        {
                            var capturedPiece = this[move];
                            this[move] = piece;
                            this[originalPosition] = null;
                            piece.MoveTo(move);

                            bool stillInCheck = IsInCheck(color);

                            // Восстановление
                            this[originalPosition] = piece;
                            piece.MoveTo(originalPosition);
                            this[move] = capturedPiece;

                            if (!stillInCheck) return false;
                        }
                    }
                }
            }
            return true;
        }

        public bool IsStalemate(Color color)
        {
            if (IsInCheck(color)) return false;

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece != null && piece.Color == color)
                    {
                        var originalPosition = piece.Position;
                        var possibleMoves = piece.GetPossibleMoves(this);

                        foreach (var move in possibleMoves)
                        {
                            var capturedPiece = this[move];
                            this[move] = piece;
                            this[originalPosition] = null;
                            piece.MoveTo(move);

                            bool stillInCheck = IsInCheck(color);

                            this[originalPosition] = piece;
                            piece.MoveTo(originalPosition);
                            this[move] = capturedPiece;

                            if (!stillInCheck) return false;
                        }
                    }
                }
            }
            return true;
        }

        // Метод для выполнения рокировки
        public void PerformCastling(Position kingFrom, Position kingTo, Position rookFrom, Position rookTo)
        {
            var king = this[kingFrom] as King;
            var rook = this[rookFrom] as Rook;

            if (king == null || rook == null) return;

            // Перемещаем короля
            this[kingFrom] = null;
            this[kingTo] = king;
            king.MoveTo(kingTo);

            // Перемещаем ладью
            this[rookFrom] = null;
            this[rookTo] = rook;
            rook.MoveTo(rookTo);
        }

        // FILE 15: Board.cs - добавьте эти методы

        public bool IsGameOver(out string result, Color currentPlayer)
        {
            result = "В процессе";

            if (IsCheckmate(currentPlayer))
            {
                result = currentPlayer == Color.White ? "Победа черных" : "Победа белых";
                return true;
            }
            else if (IsStalemate(currentPlayer))
            {
                result = "Ничья";
                return true;
            }
            else if (IsDraw())
            {
                result = "Ничья";
                return true;
            }

            return false;
        }

        private bool IsDraw()
        {
            // Проверка на недостаточность материала
            int whitePieceCount = 0;
            int blackPieceCount = 0;

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece != null)
                    {
                        if (piece.Color == Color.White)
                        {
                            whitePieceCount++;
                            // Если есть хотя бы ладья, ферзь или пешка - материал достаточен
                            if (piece.Type == PieceType.Rook || piece.Type == PieceType.Queen || piece.Type == PieceType.Pawn)
                                return false;
                        }
                        else
                        {
                            blackPieceCount++;
                            if (piece.Type == PieceType.Rook || piece.Type == PieceType.Queen || piece.Type == PieceType.Pawn)
                                return false;
                        }
                    }
                }
            }

            // Если у обеих сторон только короли или король + слон/конь - это ничья
            if ((whitePieceCount == 1 && blackPieceCount == 1) ||
                (whitePieceCount <= 2 && blackPieceCount <= 2))
            {
                return true;
            }

            return false;
        }

        // Метод для получения позиции короля
        public Position? GetKingPosition(Color color)
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece is King king && king.Color == color)
                    {
                        return new Position(x, y);
                    }
                }
            }
            return null;
        }
    }
}