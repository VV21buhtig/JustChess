using SmartChess.Commands;
using SmartChess.Models.Chess;
using SmartChess.Models.Chess.Enums;
using SmartChess.Models.Chess.Pieces;
using SmartChess.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;

namespace SmartChess.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private readonly GameSessionService _gameSessionService;
        private Board _currentBoard = new Board();
        private Models.Chess.Enums.Color _currentPlayer = Models.Chess.Enums.Color.White;
        private Models.Chess.Enums.GameState _gameState = Models.Chess.Enums.GameState.InProgress;
        private string _statusMessage = "Игра началась! Ход белых.";
        private Position? _selectedPosition;
        private Position? _pendingPromotionPosition;
        private Pawn? _pawnToPromote;
        private Window? _promotionWindow;

        public ObservableCollection<ChessSquareViewModel> BoardSquares { get; } = new ObservableCollection<ChessSquareViewModel>();
        public RelayCommand<Position> SelectPieceCommand { get; }
        public RelayCommand<Position> MovePieceCommand { get; }

        // УБИРАЕМ команды навигации из GameViewModel
        // public RelayCommand NavigateToHistoryCommand { get; }
        // public RelayCommand NavigateToProfileCommand { get; }

        // События для навигации
        public event Action? NavigateToHistoryRequested;
        public event Action? NavigateToProfileRequested;

        // ИЗМЕНЯЕМ конструктор - убираем MainViewModel
        public GameViewModel(GameSessionService gameSessionService)
        {
            _gameSessionService = gameSessionService;

            SelectPieceCommand = new RelayCommand<Position>(SelectPiece);
            MovePieceCommand = new RelayCommand<Position>(async (position) => await MovePiece(position));

            // Убираем зависимости от MainViewModel
            // NavigateToHistoryCommand = new RelayCommand(() => _mainViewModel.NavigateToHistoryCommand.Execute(null));
            // NavigateToProfileCommand = new RelayCommand(() => _mainViewModel.NavigateToProfileCommand.Execute(null));

            _gameSessionService.InitializeGame();
            _currentBoard = _gameSessionService.CurrentBoard;
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            System.Diagnostics.Trace.WriteLine($"=== INIT BOARD - Squares count: {BoardSquares.Count} ===");

            BoardSquares.Clear();

            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    var position = new Position(x, y);
                    var piece = _currentBoard[position];

                    BoardSquares.Add(new ChessSquareViewModel
                    {
                        Position = position,
                        Piece = piece,
                        BackgroundColor = GetOriginalColor(position)
                    });
                }
            }

            OnPropertyChanged(nameof(BoardSquares));
            System.Diagnostics.Trace.WriteLine($"=== BOARD UPDATED - New squares: {BoardSquares.Count} ===");
        }

        public Board CurrentBoard
        {
            get => _currentBoard;
            set
            {
                _currentBoard = value;
                OnPropertyChanged(nameof(CurrentBoard));
            }
        }

        public Models.Chess.Enums.Color CurrentPlayer
        {
            get => _currentPlayer;
            set
            {
                _currentPlayer = value;
                OnPropertyChanged(nameof(CurrentPlayer));
            }
        }

        public Models.Chess.Enums.GameState GameState
        {
            get => _gameState;
            set
            {
                _gameState = value;
                OnPropertyChanged(nameof(GameState));
                UpdateStatusMessage();
            }
        }

        private void SelectPiece(Position position)
        {
            System.Diagnostics.Trace.WriteLine($"=== SELECT PIECE: {position} ===");

            if (_selectedPosition != null)
            {
                var piece = _currentBoard[_selectedPosition.Value];
                var possibleMoves = piece.GetPossibleMoves(_currentBoard);

                System.Diagnostics.Trace.WriteLine($"Selected position: {_selectedPosition}, Target: {position}");
                System.Diagnostics.Trace.WriteLine($"Possible moves count: {possibleMoves.Count()}");

                if (possibleMoves.Contains(position))
                {
                    System.Diagnostics.Trace.WriteLine("=== VALID MOVE - MAKING MOVE ===");
                    MovePieceCommand.Execute(position);
                }
                else
                {
                    System.Diagnostics.Trace.WriteLine("=== INVALID MOVE ===");
                }

                ClearSelection();
                return;
            }

            var clickedPiece = _currentBoard[position];
            if (clickedPiece != null && clickedPiece.Color == _currentPlayer)
            {
                System.Diagnostics.Trace.WriteLine($"=== SELECTING PIECE: {clickedPiece.Type} at {position} ===");
                _selectedPosition = position;
                HighlightPossibleMoves(position);
            }
            else
            {
                System.Diagnostics.Trace.WriteLine("=== NO PIECE OR WRONG COLOR ===");
            }
        }

        private void ClearSelection()
        {
            _selectedPosition = null;

            foreach (var square in BoardSquares)
            {
                square.BackgroundColor = GetOriginalColor(square.Position);
            }
        }

        private void HighlightPossibleMoves(Position position)
        {
            var piece = _currentBoard[position];
            var possibleMoves = piece.GetPossibleMoves(_currentBoard);

            foreach (var square in BoardSquares)
            {
                square.BackgroundColor = GetOriginalColor(square.Position);

                if (possibleMoves.Contains(square.Position))
                {
                    square.BackgroundColor = Brushes.LightGreen;
                }
            }

            var selectedSquare = BoardSquares.FirstOrDefault(s => s.Position == position);
            if (selectedSquare != null)
            {
                selectedSquare.BackgroundColor = Brushes.Yellow;
            }
        }

        private Brush GetOriginalColor(Position position)
        {
            return (position.X + position.Y) % 2 == 0 ? Brushes.White : Brushes.LightGray;
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        private async Task MovePiece(Position targetPosition)
        {
            if (_selectedPosition == null) return;

            var from = _selectedPosition.Value;
            var piece = _currentBoard[from];

            // Проверяем, не пешка ли дошла до последней горизонтали
            if (piece?.Type == PieceType.Pawn)
            {
                int promoRank = piece.Color == Models.Chess.Enums.Color.White ? 7 : 0;
                if (targetPosition.Y == promoRank)
                {
                    System.Diagnostics.Trace.WriteLine($"=== PAWN PROMOTION REQUIRED: {piece.Color} pawn at {targetPosition} ===");

                    // Сначала делаем ход пешкой
                    var success = await MakeMoveCommand(from, targetPosition);
                    if (!success) return;

                    // Сохраняем данные для превращения
                    _pendingPromotionPosition = targetPosition;
                    _pawnToPromote = piece as Pawn;

                    // Показываем окно выбора фигуры
                    ShowPromotionWindow(piece.Color, targetPosition);

                    ClearSelection();
                    return;
                }
            }

            await MakeMoveCommand(from, targetPosition);
            ClearSelection();
        }

        public async Task<bool> MakeMoveCommand(Position from, Position to)
        {
            System.Diagnostics.Trace.WriteLine($"=== MAKE MOVE COMMAND: {from} -> {to} ===");

            var success = await _gameSessionService.MakeMoveAsync(from, to);
            System.Diagnostics.Trace.WriteLine($"=== MOVE RESULT: {(success ? "SUCCESS" : "FAILED")} ===");

            if (success)
            {
                CurrentBoard = _gameSessionService.CurrentBoard;
                CurrentPlayer = _gameSessionService.CurrentPlayer;
                GameState = _gameSessionService.GameState;
                InitializeBoard();
            }

            return success;
        }

        private void ShowPromotionWindow(Models.Chess.Enums.Color color, Position position)
        {
            System.Diagnostics.Trace.WriteLine($"=== SHOWING PROMOTION WINDOW at {position} for {color} ===");

            // Создаем окно
            var window = new Window
            {
                Title = "Превращение пешки",
                Width = 350,
                Height = 150,
                WindowStyle = WindowStyle.ToolWindow,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current.MainWindow,
                Topmost = true,
                ShowInTaskbar = false
            };

            // Создаем компонент выбора фигуры
            var promotionControl = new Views.Components.PromotionPopup();
            string suffix = color == Models.Chess.Enums.Color.White ? "_W.png" : "_B.png";

            promotionControl.QueenImage = $"/Resources/Images/Queen{suffix}";
            promotionControl.RookImage = $"/Resources/Images/Rook{suffix}";
            promotionControl.BishopImage = $"/Resources/Images/Bishop{suffix}";
            promotionControl.KnightImage = $"/Resources/Images/Knight{suffix}";

            // Подписываемся на выбор фигуры
            promotionControl.PieceSelected += async (pieceType) =>
            {
                System.Diagnostics.Trace.WriteLine($"=== PROMOTION SELECTED: {pieceType} ===");
                await CompletePromotion(pieceType);
                window.Close();
            };

            window.Content = promotionControl;
            window.Closed += (s, e) =>
            {
                if (_promotionWindow == window)
                {
                    _promotionWindow = null;
                    _pendingPromotionPosition = null;
                    _pawnToPromote = null;
                }
            };

            _promotionWindow = window;
            window.ShowDialog();
        }

        private async Task CompletePromotion(PieceType pieceType)
        {
            if (_pendingPromotionPosition == null || _pawnToPromote == null)
            {
                System.Diagnostics.Trace.WriteLine("=== ERROR: No pending promotion ===");
                return;
            }

            System.Diagnostics.Trace.WriteLine($"=== COMPLETING PROMOTION TO {pieceType} ===");

            // Заменяем пешку на выбранную фигуру
            ChessPiece newPiece = pieceType switch
            {
                PieceType.Queen => new Queen(_pawnToPromote.Color, _pendingPromotionPosition.Value),
                PieceType.Rook => new Rook(_pawnToPromote.Color, _pendingPromotionPosition.Value),
                PieceType.Bishop => new Bishop(_pawnToPromote.Color, _pendingPromotionPosition.Value),
                PieceType.Knight => new Knight(_pawnToPromote.Color, _pendingPromotionPosition.Value),
                _ => new Queen(_pawnToPromote.Color, _pendingPromotionPosition.Value)
            };

            // Обновляем доску
            _currentBoard[_pendingPromotionPosition.Value] = newPiece;

            // Обновляем состояние игры
            GameState = _currentBoard.IsCheckmate(CurrentPlayer) ? Models.Chess.Enums.GameState.Checkmate :
                        _currentBoard.IsStalemate(CurrentPlayer) ? Models.Chess.Enums.GameState.Stalemate :
                        _currentBoard.IsInCheck(CurrentPlayer) ? Models.Chess.Enums.GameState.Check :
                        Models.Chess.Enums.GameState.InProgress;

            // Обновляем View
            InitializeBoard();
            UpdateStatusMessage();

            System.Diagnostics.Trace.WriteLine("=== PROMOTION COMPLETED SUCCESSFULLY ===");

            // Очищаем
            _pendingPromotionPosition = null;
            _pawnToPromote = null;
            _promotionWindow = null;
        }

        private void UpdateStatusMessage()
        {
            switch (GameState)
            {
                case Models.Chess.Enums.GameState.Check:
                    StatusMessage = $"Шах! Ход {_currentPlayer} игрока.";
                    break;
                case Models.Chess.Enums.GameState.Checkmate:
                    StatusMessage = $"Мат! Победил {(_currentPlayer == Models.Chess.Enums.Color.White ? "черный" : "белый")} игрок.";
                    break;
                case Models.Chess.Enums.GameState.Stalemate:
                    StatusMessage = "Пат! Ничья.";
                    break;
                case Models.Chess.Enums.GameState.Draw:
                    StatusMessage = "Ничья.";
                    break;
                default:
                    StatusMessage = $"Ход {_currentPlayer} игрока.";
                    break;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}