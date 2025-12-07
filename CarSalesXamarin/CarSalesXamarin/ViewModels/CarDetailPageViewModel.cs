using System;
using System.Threading.Tasks;
using CarSalesXamarin.Models;
using CarSalesXamarin.Services;
using Xamarin.Forms;

namespace CarSalesXamarin.ViewModels
{
    public class CarDetailPageViewModel : BaseViewModel
    {
        private readonly int _carId;
        private Car? _car;

        public Car? Car
        {
            get => _car;
            set
            {
                if (SetProperty(ref _car, value))
                {
                    OnPropertyChanged(nameof(HasPhone));
                    OnPropertyChanged(nameof(HasEmail));
                }
            }
        }

        public bool HasPhone => !string.IsNullOrWhiteSpace(Car?.SellerPhone);
        public bool HasEmail => !string.IsNullOrWhiteSpace(Car?.SellerEmail);
        public bool IsAdmin => SessionService.Instance.IsAdmin;

        public Command CallSellerCommand { get; }
        public Command EmailSellerCommand { get; }
        public Command EditCommand { get; }
        public Command DeleteCommand { get; }

        public CarDetailPageViewModel(int carId)
        {
            _carId = carId;
            CallSellerCommand = new Command(async () => await CallSellerAsync());
            EmailSellerCommand = new Command(async () => await EmailSellerAsync());
            EditCommand = new Command(async () => await NavigateToEditAsync());
            DeleteCommand = new Command(async () => await DeleteCarAsync());
        }

        public async Task LoadCarAsync()
        {
            await ServiceLocator.InitializeAsync();
            var repository = ServiceLocator.CarRepository;
            if (repository == null) return;

            Car = await repository.GetCarByIdAsync(_carId);
            if (Car == null)
            {
                var navigation = Application.Current.MainPage as NavigationPage;
                if (navigation?.CurrentPage != null)
                {
                    await navigation.CurrentPage.DisplayAlert("Not found", "Car no longer exists.", "OK");
                    await navigation.CurrentPage.Navigation.PopAsync();
                }
                return;
            }
        }

        private async Task CallSellerAsync()
        {
            if (string.IsNullOrWhiteSpace(Car?.SellerPhone)) return;

            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage != null)
            {
                await navigation.CurrentPage.DisplayAlert("Call Seller", $"Dial {Car.SellerPhone}", "OK");
            }
        }

        private async Task EmailSellerAsync()
        {
            if (string.IsNullOrWhiteSpace(Car?.SellerEmail)) return;

            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage != null)
            {
                await navigation.CurrentPage.DisplayAlert("Email Seller", $"Compose email to {Car.SellerEmail}", "OK");
            }
        }

        private async Task NavigateToEditAsync()
        {
            if (Car == null) return;

            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage != null)
            {
                await navigation.CurrentPage.Navigation.PushAsync(new Views.EditCarPage(Car.Id));
            }
        }

        private async Task DeleteCarAsync()
        {
            if (Car == null) return;

            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var confirm = await navigation.CurrentPage.DisplayAlert("Delete Car", "Are you sure you want to delete this car?", "Delete", "Cancel");
            if (!confirm) return;

            await ServiceLocator.InitializeAsync();
            var repository = ServiceLocator.CarRepository;
            if (repository == null) return;

            await repository.SoftDeleteAsync(Car.Id);
            await navigation.CurrentPage.DisplayAlert("Deleted", "Car removed from listings.", "OK");
            await navigation.CurrentPage.Navigation.PopAsync();
        }
    }
}




