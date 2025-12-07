using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CarSalesXamarin.Models;
using CarSalesXamarin.Services;
using Xamarin.Forms;

namespace CarSalesXamarin.ViewModels
{
    public class AdminUsersPageViewModel : BaseViewModel
    {
        private string _searchText = string.Empty;

        public ObservableCollection<AdminUserItem> Users { get; } = new ObservableCollection<AdminUserItem>();

        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        public Command RefreshCommand { get; }
        public Command SearchCommand { get; }
        public Command ActivateCommand { get; }
        public Command DeactivateCommand { get; }
        public Command DeleteCommand { get; }
        public Command<string> UserActivateCommand { get; }
        public Command<string> UserDeactivateCommand { get; }

        public AdminUsersPageViewModel()
        {
            RefreshCommand = new Command(async () => await LoadUsersAsync());
            SearchCommand = new Command(async () => await LoadUsersAsync(SearchText));
            ActivateCommand = new Command(async () => await ActivateUsersAsync());
            DeactivateCommand = new Command(async () => await DeactivateUsersAsync());
            DeleteCommand = new Command(async () => await DeleteUsersAsync());
            UserActivateCommand = new Command<string>(async (userId) => await ActivateUserAsync(userId));
            UserDeactivateCommand = new Command<string>(async (userId) => await DeactivateUserAsync(userId));
        }

        public async Task LoadUsersAsync(string? search = null)
        {
            try
            {
                IsBusy = true;
                await ServiceLocator.InitializeAsync();
                var repo = ServiceLocator.AdminUserRepository;
                if (repo == null) return;

                var users = await repo.GetUsersAsync(search);
                Users.Clear();
                foreach (var user in users)
                {
                    Users.Add(new AdminUserItem { User = user });
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ActivateUsersAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var selected = Users.Where(u => u.IsSelected && u.CanActivate).Select(u => u.User).ToList();
            if (!selected.Any())
            {
                await navigation.CurrentPage.DisplayAlert("Activate", "Select at least one non-admin user to activate.", "OK");
                return;
            }

            var confirm = await navigation.CurrentPage.DisplayAlert("Activate Users", $"Activate {selected.Count} user(s)?", "Activate", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.AdminUserRepository;
            if (repo == null) return;
            await repo.ActivateUsersAsync(selected);
            await LoadUsersAsync(SearchText);
        }

        private async Task DeactivateUsersAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var selected = Users.Where(u => u.IsSelected && u.CanDeactivate).Select(u => u.User).ToList();
            if (!selected.Any())
            {
                await navigation.CurrentPage.DisplayAlert("Deactivate", "Select at least one non-admin user to deactivate.", "OK");
                return;
            }

            var confirm = await navigation.CurrentPage.DisplayAlert("Deactivate Users", $"Deactivate {selected.Count} user(s)?", "Deactivate", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.AdminUserRepository;
            if (repo == null) return;
            await repo.DeactivateUsersAsync(selected);
            await LoadUsersAsync(SearchText);
        }

        private async Task DeleteUsersAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var selected = Users.Where(u => u.IsSelected && u.CanDelete).Select(u => u.User).ToList();
            if (!selected.Any())
            {
                await navigation.CurrentPage.DisplayAlert("Delete", "Select at least one non-admin user to delete.", "OK");
                return;
            }

            var confirm = await navigation.CurrentPage.DisplayAlert("Delete Users", $"Delete {selected.Count} user(s)?", "Delete", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.AdminUserRepository;
            if (repo == null) return;
            await repo.DeleteUsersAsync(selected);
            await LoadUsersAsync(SearchText);
        }

        private async Task ActivateUserAsync(string userId)
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var user = Users.FirstOrDefault(u => u.User.Id == userId);
            if (user == null || !user.CanActivate) return;

            var confirm = await navigation.CurrentPage.DisplayAlert("Activate User", $"Activate user '{user.User.UserName}'?", "Activate", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.AdminUserRepository;
            if (repo == null) return;
            await repo.ActivateUsersAsync(new[] { user.User });
            await LoadUsersAsync(SearchText);
        }

        private async Task DeactivateUserAsync(string userId)
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var user = Users.FirstOrDefault(u => u.User.Id == userId);
            if (user == null || !user.CanDeactivate) return;

            var confirm = await navigation.CurrentPage.DisplayAlert("Deactivate User", $"Deactivate user '{user.User.UserName}'?", "Deactivate", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.AdminUserRepository;
            if (repo == null) return;
            await repo.DeactivateUsersAsync(new[] { user.User });
            await LoadUsersAsync(SearchText);
        }

        public class AdminUserItem : INotifyPropertyChanged
        {
            private ApplicationUser _user = new ApplicationUser();
            private bool _isSelected;

            public ApplicationUser User
            {
                get => _user;
                set
                {
                    if (_user == value) return;
                    _user = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(StatusText));
                    OnPropertyChanged(nameof(IsAdmin));
                    OnPropertyChanged(nameof(CanActivate));
                    OnPropertyChanged(nameof(CanDeactivate));
                    OnPropertyChanged(nameof(CanDelete));
                }
            }

            public bool IsSelected
            {
                get => _isSelected;
                set
                {
                    if (_isSelected == value) return;
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }

            public string StatusText => User.IsActive ? "Active" : "Inactive";
            public bool IsAdmin => User.Role == (int)UserRole.Admin;
            public bool CanActivate => !User.IsActive && !IsAdmin;
            public bool CanDeactivate => User.IsActive && !IsAdmin;
            public bool CanDelete => !IsAdmin;

            public event PropertyChangedEventHandler? PropertyChanged;

            private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}




