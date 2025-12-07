using System;
using System.ComponentModel;
using CarSalesXamarin.Models;

namespace CarSalesXamarin.Services
{
    public class SessionService : INotifyPropertyChanged
    {
        public static SessionService Instance { get; } = new SessionService();

        private ApplicationUser? _currentUser;

        public ApplicationUser? CurrentUser
        {
            get => _currentUser;
            private set
            {
                if (_currentUser == value) return;
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
                OnPropertyChanged(nameof(IsLoggedIn));
                OnPropertyChanged(nameof(IsAdmin));
                OnPropertyChanged(nameof(DisplayName));
            }
        }

        public bool IsLoggedIn => CurrentUser != null;
        public bool IsAdmin => CurrentUser?.Role == (int)UserRole.Admin;
        public string DisplayName => CurrentUser?.DisplayName ?? CurrentUser?.UserName ?? "Guest";

        public event PropertyChangedEventHandler? PropertyChanged;

        public void SetUser(ApplicationUser user)
        {
            CurrentUser = user ?? throw new ArgumentNullException(nameof(user));
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}






