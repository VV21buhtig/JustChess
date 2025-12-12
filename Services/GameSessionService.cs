// FILE 39: GameSessionService.cs - ПОЛНЫЙ КОД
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
        private bool _isGameOver = false;
        private string _gameResult = "В процессе";

        public bool IsGameOver => _isGameOver;
        public string GameResult => _gameResult;

        // Событие для уведомления о завершении игры
        public event Action<string>? OnGameCompleted;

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
            _isGameOver = false;
            _gameResult = "В процессе";

            if (_currentUser != null)
            {
                _currentGame = new Game
                {
                    UserId = _currentUser.Id,
                    StartTime = DateTime.Now,
                    Result = "В процессе",
                    MoveCount = 0
                };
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

            await InitializeGame();
        }

        public async Task<bool> MakeMoveAsync(Position from, Position to)
        {
            if (_isGameOver)
            {
                System.Diagnostics.Trace.WriteLine("=== GAME IS ALREADY OVER ===");
                return false;
            }

            System.Diagnostics.Trace.WriteLine($"=== GAME SESSION MAKE MOVE: {from} -> {to} ===");

            bool moveSuccess = await _chessEngine.MakeMoveAsync(from, to);
            System.Diagnostics.Trace.WriteLine($"ChessEngine move success: {moveSuccess}");

            if (moveSuccess)
            {
                CurrentBoard = _chessEngine.CurrentBoard;
                CurrentPlayer = _chessEngine.CurrentPlayer;
                GameState = _chessEngine.GameState;

                System.Diagnostics.Trace.WriteLine($"=== MOVE SUCCESS IN SESSION! CurrentPlayer: {CurrentPlayer}, GameState: {GameState} ===");

                // Сохранение хода в БД
                if (_currentGame != null && _currentUser != null)
                {
                    _currentGame.MoveCount++;

                    var pieceAtDestination = CurrentBoard[to];
                    var move = new Move
                    {
                        GameId = _currentGame.Id,
                        MoveNumber = _currentGame.MoveCount,
                        FromPosition = from.ToChessNotation(),
                        ToPosition = to.ToChessNotation(),
                        PieceType = pieceAtDestination?.Type.ToString() ?? "",
                        Color = (CurrentPlayer == Models.Chess.Enums.Color.White ?
                                Models.Chess.Enums.Color.Black :
                                Models.Chess.Enums.Color.White).ToString(),
                        IsCheck = GameState == Models.Chess.Enums.GameState.Check,
                        IsCheckmate = GameState == Models.Chess.Enums.GameState.Checkmate
                    };

                    await _databaseService.CreateMoveAsync(move);

                    // Проверяем, завершена ли игра
                    if (GameState == Models.Chess.Enums.GameState.Checkmate ||
                        GameState == Models.Chess.Enums.GameState.Stalemate)
                    {
                        await CompleteGameAsync();
                    }
                }
            }
            else
            {
                System.Diagnostics.Trace.WriteLine("=== MOVE FAILED IN SESSION ===");
            }

            return moveSuccess;
        }

        private async Task CompleteGameAsync()
        {
            if (_currentGame == null || _isGameOver) return;

            _isGameOver = true;
            _currentGame.EndTime = DateTime.Now;

            // Определяем результат игры
            if (GameState == Models.Chess.Enums.GameState.Checkmate)
            {
                // Кто поставил мат? Тот, кто только что сходил (противоположный CurrentPlayer)
                Color winner = CurrentPlayer == Models.Chess.Enums.Color.White ?
                              Models.Chess.Enums.Color.Black :
                              Models.Chess.Enums.Color.White;

                _gameResult = winner == Models.Chess.Enums.Color.White ?
                             "Победа белых" : "Победа черных";

                _currentGame.Result = _gameResult;
                System.Diagnostics.Trace.WriteLine($"=== GAME COMPLETED: {_gameResult} ===");
            }
            else if (GameState == Models.Chess.Enums.GameState.Stalemate)
            {
                _gameResult = "Ничья";
                _currentGame.Result = _gameResult;
                System.Diagnostics.Trace.WriteLine("=== GAME COMPLETED: Draw (stalemate) ===");
            }

            // Сохраняем игру в БД
            await _databaseService.SaveChangesAsync();

            // Вызываем событие завершения игры
            OnGameCompleted?.Invoke(_gameResult);
        }

        public async Task<Models.Chess.Enums.GameState> GetGameStateAsync()
        {
            return await _chessEngine.GetGameStateAsync();
        }

        public Game? GetCurrentGame() => _currentGame;

        // Метод для добровольной сдачи
        public async Task<bool> ResignGameAsync(Color resigningPlayer)
        {
            if (_currentGame == null || _isGameOver) return false;

            _isGameOver = true;
            _currentGame.EndTime = DateTime.Now;

            _gameResult = resigningPlayer == Models.Chess.Enums.Color.White ?
                         "Победа черных (сдача)" : "Победа белых (сдача)";

            _currentGame.Result = _gameResult;

            await _databaseService.SaveChangesAsync();

            OnGameCompleted?.Invoke(_gameResult);
            return true;
        }
    }
}