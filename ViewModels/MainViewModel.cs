// FILE 51: MainViewModel.cs - ПОЛНЫЙ КОД
using SmartChess.Commands;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SmartChess.Models.Entities;
using System.Threading.Tasks;
using System.Windows;

namespace SmartChess.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object _currentView;
        private User? _currentUser;
        private string _statusMessage = "";

        public MainViewModel(
            AuthViewModel authViewModel,
            GameViewModel gameViewModel,
            HistoryViewModel historyViewModel,
            ProfileViewModel profileViewModel)
        {
            AuthViewModel = authViewModel;
            GameViewModel = gameViewModel;
            HistoryViewModel = historyViewModel;
            ProfileViewModel = profileViewModel;

            // Команды навигации
            NavigateToGameCommand = new RelayCommand(async () =>
            {
                CurrentView = GameViewModel;
                await TryLoadCurrentViewAsync();
            });

            NavigateToHistoryCommand = new RelayCommand(async () =>
            {
                CurrentView = HistoryViewModel;
                await TryLoadCurrentViewAsync();
            });

            NavigateToProfileCommand = new RelayCommand(async () =>
            {
                CurrentView = ProfileViewModel;
                await TryLoadCurrentViewAsync();
            });

            NavigateToAuthCommand = new RelayCommand(() =>
            {
                CurrentView = AuthViewModel;
                AuthViewModel.IsRegisterMode = false;
                AuthViewModel.Login = "";
                AuthViewModel.Password = "";
                AuthViewModel.ConfirmPassword = "";
                AuthViewModel.Message = "";
            });

            LogoutCommand = new RelayCommand(Logout);

            // Подписываемся на события из AuthViewModel
            AuthViewModel.LoginSuccess += OnAuthLoginSuccess;
            AuthViewModel.RegistrationSuccess += OnAuthRegistrationSuccess;

            // Подписываемся на события из GameViewModel
            GameViewModel.NavigateToHistoryRequested += async () =>
            {
                CurrentView = HistoryViewModel;
                await TryLoadCurrentViewAsync();
            };

            GameViewModel.NavigateToProfileRequested += async () =>
            {
                CurrentView = ProfileViewModel;
                await TryLoadCurrentViewAsync();
            };

            // Начинаем с экрана авторизации
            CurrentView = AuthViewModel;
        }

        private async Task TryLoadCurrentViewAsync()
        {
            if (CurrentView is ILoadableViewModel loadableViewModel)
            {
                await loadableViewModel.LoadAsync(CurrentUser);
            }
        }

        private async void OnAuthLoginSuccess(User user)
        {
            CurrentUser = user;
            StatusMessage = $"Добро пожаловать, {user.Login}!";

            // Переходим к игре и загружаем данные
            CurrentView = GameViewModel;
            await TryLoadCurrentViewAsync();
        }

        private void OnAuthRegistrationSuccess()
        {
            StatusMessage = "Регистрация успешна! Теперь войдите в систему.";
            AuthViewModel.Message = StatusMessage;
            AuthViewModel.IsRegisterMode = false;
        }

        private void Logout()
        {
            CurrentUser = null;
            StatusMessage = "Вы вышли из системы.";
            NavigateToAuthCommand.Execute(null);
        }

        // Команды
        public RelayCommand NavigateToGameCommand { get; }
        public RelayCommand NavigateToHistoryCommand { get; }
        public RelayCommand NavigateToProfileCommand { get; }
        public RelayCommand NavigateToAuthCommand { get; }
        public RelayCommand LogoutCommand { get; }

        // Свойства
        public AuthViewModel AuthViewModel { get; }
        public GameViewModel GameViewModel { get; }
        public HistoryViewModel HistoryViewModel { get; }
        public ProfileViewModel ProfileViewModel { get; }

        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public User? CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentUserName));
                OnPropertyChanged(nameof(IsAuthenticated));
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

        public string? CurrentUserName => CurrentUser?.Login;
        public bool IsAuthenticated => CurrentUser != null;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}