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
    public class AdminCarsPageViewModel : BaseViewModel
    {
        private int _totalCarsCount;
        private int _activeCarsCount;
        private int _inactiveCarsCount;

        public ObservableCollection<AdminCarItem> Cars { get; } = new ObservableCollection<AdminCarItem>();

        public int TotalCarsCount
        {
            get => _totalCarsCount;
            set => SetProperty(ref _totalCarsCount, value);
        }

        public int ActiveCarsCount
        {
            get => _activeCarsCount;
            set => SetProperty(ref _activeCarsCount, value);
        }

        public int InactiveCarsCount
        {
            get => _inactiveCarsCount;
            set => SetProperty(ref _inactiveCarsCount, value);
        }

        public Command RefreshCommand { get; }
        public Command<int> SoftDeleteCommand { get; }
        public Command<int> HardDeleteCommand { get; }
        public Command<int> EditCommand { get; }
        public Command<int> RestoreCommand { get; }
        public Command BulkSoftDeleteCommand { get; }
        public Command BulkHardDeleteCommand { get; }
        public Command BulkRestoreCommand { get; }

        public AdminCarsPageViewModel()
        {
            RefreshCommand = new Command(async () => await LoadCarsAsync());
            SoftDeleteCommand = new Command<int>(async (id) => await SoftDeleteCarAsync(id));
            HardDeleteCommand = new Command<int>(async (id) => await HardDeleteCarAsync(id));
            EditCommand = new Command<int>(async (id) => await EditCarAsync(id));
            RestoreCommand = new Command<int>(async (id) => await RestoreCarAsync(id));
            BulkSoftDeleteCommand = new Command(async () => await BulkSoftDeleteAsync());
            BulkHardDeleteCommand = new Command(async () => await BulkHardDeleteAsync());
            BulkRestoreCommand = new Command(async () => await BulkRestoreAsync());
        }

        public async Task LoadCarsAsync()
        {
            try
            {
                IsBusy = true;
                await ServiceLocator.InitializeAsync();
                var repo = ServiceLocator.CarRepository;
                if (repo == null) return;

                var cars = await repo.GetCarsAsync(includeInactive: true);
                Cars.Clear();
                foreach (var car in cars)
                {
                    Cars.Add(new AdminCarItem { Car = car });
                }

                // Update car counts
                TotalCarsCount = await repo.GetTotalCarsCountAsync(includeInactive: true);
                ActiveCarsCount = await repo.GetTotalCarsCountAsync(includeInactive: false);
                InactiveCarsCount = TotalCarsCount - ActiveCarsCount;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task SoftDeleteCarAsync(int id)
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var confirm = await navigation.CurrentPage.DisplayAlert("Soft Delete Car", "Soft delete this car? (It can be recovered)", "Delete", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.CarRepository;
            if (repo == null) return;
            await repo.SoftDeleteAsync(id);
            await LoadCarsAsync();
        }

        private async Task HardDeleteCarAsync(int id)
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var confirm = await navigation.CurrentPage.DisplayAlert("⚠️ WARNING: Hard Delete",
                $"Are you sure you want to PERMANENTLY delete car #{id}?\n\nThis action cannot be undone!",
                "Delete Forever", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.CarRepository;
            if (repo == null) return;
            await repo.HardDeleteAsync(id);
            await LoadCarsAsync();
        }

        private async Task EditCarAsync(int id)
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage != null)
            {
                await navigation.CurrentPage.Navigation.PushAsync(new Views.EditCarPage(id));
            }
        }

        private async Task RestoreCarAsync(int id)
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var confirm = await navigation.CurrentPage.DisplayAlert("Restore Car", $"Restore car #{id}?", "Restore", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.CarRepository;
            if (repo == null) return;
            await repo.RestoreAsync(id);
            await LoadCarsAsync();
        }

        private async Task BulkSoftDeleteAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var ids = Cars.Where(c => c.IsSelected).Select(c => c.Car.Id).ToList();
            if (!ids.Any())
            {
                await navigation.CurrentPage.DisplayAlert("Bulk Soft Delete", "Select at least one car.", "OK");
                return;
            }

            var confirm = await navigation.CurrentPage.DisplayAlert("Bulk Soft Delete", $"Soft delete {ids.Count} car(s)? (They can be recovered)", "Delete", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.CarRepository;
            if (repo == null) return;

            foreach (var id in ids)
            {
                await repo.SoftDeleteAsync(id);
            }
            await LoadCarsAsync();
        }

        private async Task BulkHardDeleteAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var ids = Cars.Where(c => c.IsSelected).Select(c => c.Car.Id).ToList();
            if (!ids.Any())
            {
                await navigation.CurrentPage.DisplayAlert("Bulk Hard Delete", "Select at least one car.", "OK");
                return;
            }

            var confirm = await navigation.CurrentPage.DisplayAlert("⚠️ WARNING: Bulk Hard Delete",
                $"Are you sure you want to PERMANENTLY delete {ids.Count} car(s)?\n\nThis action cannot be undone!",
                "Delete Forever", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.CarRepository;
            if (repo == null) return;

            await repo.BulkHardDeleteAsync(ids);
            await LoadCarsAsync();
        }

        private async Task BulkRestoreAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var ids = Cars.Where(c => c.IsSelected).Select(c => c.Car.Id).ToList();
            if (!ids.Any())
            {
                await navigation.CurrentPage.DisplayAlert("Bulk Restore", "Select at least one car.", "OK");
                return;
            }

            var confirm = await navigation.CurrentPage.DisplayAlert("Bulk Restore", $"Restore {ids.Count} car(s)?", "Restore", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.CarRepository;
            if (repo == null) return;

            await repo.BulkRestoreAsync(ids);
            await LoadCarsAsync();
        }

        public class AdminCarItem : INotifyPropertyChanged
        {
            private Car _car = new Car();
            private bool _isSelected;

            public Car Car
            {
                get => _car;
                set
                {
                    if (_car == value) return;
                    _car = value;
                    OnPropertyChanged();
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

            public event PropertyChangedEventHandler? PropertyChanged;

            private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}




