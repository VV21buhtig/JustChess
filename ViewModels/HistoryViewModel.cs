// FILE 50: HistoryViewModel.cs - ПОЛНЫЙ КОД
using SmartChess.Commands;
using SmartChess.Models.Entities;
using SmartChess.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace SmartChess.ViewModels
{
    public class HistoryViewModel : INotifyPropertyChanged, ILoadableViewModel
    {
        private readonly DatabaseService _databaseService;
        private ObservableCollection<Game> _games = new ObservableCollection<Game>();
        private bool _isLoading;
        private User? _currentUser;
        private string _statusMessage = "";

        public HistoryViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            LoadGamesCommand = new RelayCommand(async () => await LoadGamesForCurrentUserAsync());
        }

        public ObservableCollection<Game> Games
        {
            get => _games;
            set
            {
                _games = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowLoading));
                OnPropertyChanged(nameof(ShowContent));
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public bool ShowLoading => IsLoading;
        public bool ShowContent => !IsLoading;
        public bool HasGames => Games.Count > 0;
        public bool NoGames => !HasGames && !IsLoading;

        public RelayCommand LoadGamesCommand { get; }

        public async Task LoadAsync(User? user)
        {
            _currentUser = user;
            await LoadGamesForCurrentUserAsync();
        }

        private async Task LoadGamesForCurrentUserAsync()
        {
            if (_currentUser == null)
            {
                Games.Clear();
                StatusMessage = "Войдите в систему для просмотра истории игр";
                return;
            }

            IsLoading = true;
            StatusMessage = "Загрузка истории игр...";

            try
            {
                var games = await _databaseService.GetGamesByUserIdAsync(_currentUser.Id);
                Games = new ObservableCollection<Game>(games);

                StatusMessage = games.Count > 0
                    ? $"Загружено {games.Count} игр"
                    : "Игр не найдено";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки: {ex.Message}";
                Games.Clear();
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Метод для обновления списка игр после завершения новой игры
        public async Task RefreshGamesAsync()
        {
            await LoadGamesForCurrentUserAsync();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}