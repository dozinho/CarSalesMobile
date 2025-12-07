using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CarSalesXamarin.Models;
using CarSalesXamarin.Services;
using CarSalesXamarin.Views;
using Xamarin.Forms;

namespace CarSalesXamarin.ViewModels
{
    public class MainPageViewModel : BaseViewModel
    {
        private bool _initialized;
        private string _currentFilter = "All";
        private string _searchText = string.Empty;
        private bool _showAddCarButton;
        private bool _showAdminToolbar;

        public ObservableCollection<Car> Cars { get; } = new ObservableCollection<Car>();

        public bool ShowAddCarButton
        {
            get => _showAddCarButton;
            set => SetProperty(ref _showAddCarButton, value);
        }

        public bool ShowAdminToolbar
        {
            get => _showAdminToolbar;
            set => SetProperty(ref _showAdminToolbar, value);
        }

        public bool HasCars => Cars.Count > 0 && !IsBusy;
        public bool IsEmpty => Cars.Count == 0 && !IsBusy;

        public Command SearchCommand { get; }
        public Command<string> FilterCommand { get; }
        public Command<Car> CarSelectedCommand { get; }
        public Command AddCarCommand { get; }
        public Command ProfileCommand { get; }
        public Command LogoutCommand { get; }
        public Command AdminCommand { get; }

        public MainPageViewModel()
        {
            SearchCommand = new Command(async () => await LoadCarsAsync());
            FilterCommand = new Command<string>(async (filter) => await OnFilterSelectedAsync(filter ?? "All"));
            CarSelectedCommand = new Command<Car>(async (car) => await OnCarSelectedAsync(car));
            AddCarCommand = new Command(async () => await NavigateToAddCarAsync());
            ProfileCommand = new Command(async () => await NavigateToProfileAsync());
            LogoutCommand = new Command(PerformLogout);
            AdminCommand = new Command(async () => await NavigateToAdminAsync());
        }

        public async Task OnAppearingAsync()
        {
            if (!SessionService.Instance.IsLoggedIn)
            {
                Application.Current.MainPage = new NavigationPage(new LoginPage());
                return;
            }

            ShowAddCarButton = SessionService.Instance.IsAdmin;
            ShowAdminToolbar = SessionService.Instance.IsAdmin;

            if (_initialized)
            {
                await LoadCarsAsync();
                return;
            }

            _initialized = true;
            await LoadCarsAsync();
        }

        public async Task LoadCarsAsync()
        {
            try
            {
                IsBusy = true;
                StatusMessage = "Loading cars...";

                await ServiceLocator.InitializeAsync();
                var repository = ServiceLocator.CarRepository;

                if (repository == null)
                {
                    StatusMessage = "Data service not available. Check configuration.";
                    return;
                }

                var cars = await repository.GetCarsAsync(_searchText, _currentFilter == "All" ? null : _currentFilter);

                Cars.Clear();
                foreach (var car in cars)
                {
                    Cars.Add(car);
                }

                StatusMessage = Cars.Count > 0
                    ? $"Loaded {Cars.Count} cars."
                    : "No cars found.";
            }
            catch (System.Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
                OnPropertyChanged(nameof(HasCars));
                OnPropertyChanged(nameof(IsEmpty));
            }
        }

        public void OnSearchTextChanged(string searchText)
        {
            _searchText = searchText?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(_searchText))
            {
                _ = LoadCarsAsync();
            }
        }

        private async Task OnFilterSelectedAsync(string filter)
        {
            _currentFilter = filter ?? "All";
            await LoadCarsAsync();
        }

        private async Task OnCarSelectedAsync(Car? car)
        {
            if (car == null) return;

            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage != null)
            {
                await navigation.CurrentPage.Navigation.PushAsync(new CarDetailPage(car.Id));
            }
        }

        private async Task NavigateToAddCarAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage != null)
            {
                await navigation.CurrentPage.Navigation.PushAsync(new EditCarPage());
            }
        }

        private async Task NavigateToProfileAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage != null)
            {
                await navigation.CurrentPage.Navigation.PushAsync(new ProfilePage());
            }
        }

        private void PerformLogout()
        {
            SessionService.Instance.Logout();
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }

        private async Task NavigateToAdminAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage != null)
            {
                await navigation.CurrentPage.Navigation.PushAsync(new AdminDashboardPage());
            }
        }

        public string GetCurrentFilter() => _currentFilter;
    }
}

