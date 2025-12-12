using SmartChess.Models.Chess;
using SmartChess.Models.Chess.Enums;
using SmartChess.Models.Entities;
using System;
using System.Threading.Tasks;

namespace SmartChess.Services
{
    public class GameSessionService
    {
        public Board CurrentBoard { get; private set; } = new Board();
        public Models.Chess.Enums.Color CurrentPlayer { get; private set; } = Models.Chess.Enums.Color.White;
        public Models.Chess.Enums.GameState GameState { get; private set; } = Models.Chess.Enums.GameState.InProgress;

        private readonly IChessEngine _chessEngine;
        private readonly DatabaseService _databaseService;
        private User? _currentUser;
        private Game? _currentGame;

        public GameSessionService(IChessEngine chessEngine, DatabaseService databaseService)
        {
            _chessEngine = chessEngine;
            _databaseService = databaseService;
        }

        public async Task InitializeGame()
        {
            _chessEngine.InitializeGame();
            CurrentBoard = _chessEngine.CurrentBoard;
            CurrentPlayer = _chessEngine.CurrentPlayer;
            GameState = _chessEngine.GameState;

            if (_currentUser != null)
            {
                _currentGame = new Game { UserId = _currentUser.Id };
                _currentGame = await _databaseService.CreateGameAsync(_currentGame);
            }
        }

        public async Task StartNewGameAsync(User user)
        {
            _currentUser = user;

            // Завершаем предыдущую игру, если есть
            if (_currentGame != null && _currentGame.Result == "В процессе")
            {
                _currentGame.EndTime = DateTime.Now;
                _currentGame.Result = "Прервана";
                await _databaseService.SaveChangesAsync();
            }

            // Создаем новую игру в БД
            _currentGame = new Game
            {
                UserId = user.Id,
                StartTime = DateTime.Now,
                Result = "В процессе",
                MoveCount = 0
            };
            _currentGame = await _databaseService.CreateGameAsync(_currentGame);

            await InitializeGame();
        }

        // FILE 39: GameSessionService.cs - ИСПРАВЬТЕ метод MakeMoveAsync

        public async Task<bool> MakeMoveAsync(Position from, Position to)
        {
            System.Diagnostics.Trace.WriteLine($"=== GAME SESSION MAKE MOVE: {from} -> {to} ===");

            // Вызов метода из ChessEngine
            bool moveSuccess = await _chessEngine.MakeMoveAsync(from, to);
            System.Diagnostics.Trace.WriteLine($"ChessEngine move success: {moveSuccess}");

            if (moveSuccess)
            {
                // !!! ИСПРАВЛЕНО: ОБНОВЛЯЕМ состояние из ChessEngine (но НЕ меняем CurrentPlayer дважды) !!!
                CurrentBoard = _chessEngine.CurrentBoard;
                CurrentPlayer = _chessEngine.CurrentPlayer;  // ChessEngine уже сменил игрока
                GameState = _chessEngine.GameState;

                System.Diagnostics.Trace.WriteLine($"=== MOVE SUCCESS IN SESSION! CurrentPlayer: {CurrentPlayer} ===");

                // Запись хода в БД (если есть текущая игра)
                if (_currentGame != null && _currentUser != null)
                {
                    // Обновляем счетчик ходов
                    _currentGame.MoveCount++;

                    // Сохраняем ход в БД
                    var pieceAtDestination = _chessEngine.CurrentBoard[to];
                    var move = new Move
                    {
                        GameId = _currentGame.Id,
                        MoveNumber = _currentGame.MoveCount,
                        FromPosition = from.ToChessNotation(),
                        ToPosition = to.ToChessNotation(),
                        PieceType = pieceAtDestination?.Type.ToString() ?? "",
                        // !!! ИСПРАВЛЕНО: Цвет фигуры, которая сходила (противоположный CurrentPlayer) !!!
                        Color = (CurrentPlayer == Models.Chess.Enums.Color.White ?
                                Models.Chess.Enums.Color.Black :
                                Models.Chess.Enums.Color.White).ToString(),
                        IsCheck = _chessEngine.GameState == GameState.Check,
                        IsCheckmate = _chessEngine.GameState == GameState.Checkmate
                    };

                    await _databaseService.CreateMoveAsync(move);

                    // Если игра завершена, обновляем запись в БД
                    if (GameState != Models.Chess.Enums.GameState.InProgress &&
                        GameState != Models.Chess.Enums.GameState.Check)
                    {
                        _currentGame.EndTime = DateTime.Now;
                        _currentGame.Result = GameState switch
                        {
                            Models.Chess.Enums.GameState.Checkmate =>
                                CurrentPlayer == Models.Chess.Enums.Color.White ? "Победа черных" : "Победа белых",
                            Models.Chess.Enums.GameState.Stalemate => "Ничья",
                            Models.Chess.Enums.GameState.Draw => "Ничья",
                            _ => _currentGame.Result
                        };

                        await _databaseService.SaveChangesAsync();
                    }
                }
            }
            else
            {
                System.Diagnostics.Trace.WriteLine("=== MOVE FAILED IN SESSION ===");
            }

            return moveSuccess;
        }

        public async Task<Models.Chess.Enums.GameState> GetGameStateAsync()
        {
            return await _chessEngine.GetGameStateAsync();
        }
    }
}