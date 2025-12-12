// FILE 52: ProfileViewModel.cs - ПОЛНЫЙ КОД
using SmartChess.Commands;
using SmartChess.Models.Entities;
using SmartChess.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace SmartChess.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged, ILoadableViewModel
    {
        private readonly DatabaseService _databaseService;
        private User? _user;
        private bool _isLoading;
        private User? _currentUser;
        private string _statusMessage = "";

        public ProfileViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            RefreshProfileCommand = new RelayCommand(async () => await LoadProfileForCurrentUserAsync());
        }

        // FILE 52: ProfileViewModel.cs - исправленный сеттер свойства User

        public User? User
        {
            get => _user;
            set
            {
                _user = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(GamesCount));
                OnPropertyChanged(nameof(AccountAge));
                OnPropertyChanged(nameof(LastLoginFormatted));
                // ИСПРАВЛЕНО: удалили строку с ShowProfileData
                // Вместо этого добавляем уведомления для ShowContent и ShowNoData
                OnPropertyChanged(nameof(ShowContent));
                OnPropertyChanged(nameof(ShowNoData));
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

        public int GamesCount => User?.Games?.Count ?? 0;

        public string AccountAge => User?.CreatedAt.ToString("dd.MM.yyyy") ?? "Неизвестно";

        public string LastLoginFormatted => User?.LastLogin?.ToString("dd.MM.yyyy HH:mm") ?? "Никогда";

        public bool ShowLoading => IsLoading;
        public bool ShowContent => !IsLoading && User != null;
        public bool ShowNoData => !IsLoading && User == null;

        public RelayCommand RefreshProfileCommand { get; }

        public async Task LoadAsync(User? user)
        {
            _currentUser = user;
            await LoadProfileForCurrentUserAsync();
        }

        private async Task LoadProfileForCurrentUserAsync()
        {
            if (_currentUser == null)
            {
                User = null;
                StatusMessage = "Войдите в систему для просмотра профиля";
                return;
            }

            IsLoading = true;
            StatusMessage = "Загрузка профиля...";

            try
            {
                // Загружаем свежие данные пользователя из базы
                var freshUser = await _databaseService.GetUserByIdAsync(_currentUser.Id);
                if (freshUser != null)
                {
                    User = freshUser;
                    StatusMessage = "Профиль загружен";
                }
                else
                {
                    User = null;
                    StatusMessage = "Пользователь не найден";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки: {ex.Message}";
                User = null;
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Метод для обновления профиля после завершения игры
        public async Task RefreshProfileAsync()
        {
            await LoadProfileForCurrentUserAsync();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}