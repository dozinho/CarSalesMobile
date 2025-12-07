using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using CarSalesXamarin.Models;
using CarSalesXamarin.Services;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace CarSalesXamarin.ViewModels
{
    public class EditCarPageViewModel : BaseViewModel
    {
        private readonly int? _carId;
        private Car _car = new Car();
        private string _make = string.Empty;
        private string _model = string.Empty;
        private string _year = string.Empty;
        private string _price = string.Empty;
        private string _color = string.Empty;
        private string _imageName = string.Empty;
        private string _description = string.Empty;
        private string _mileage = string.Empty;
        private int _fuelTypeIndex = -1;
        private int _transmissionIndex = -1;
        private string _sellerPhone = string.Empty;
        private string _sellerEmail = string.Empty;
        private bool _isActive = true;
        private ImageSource? _imagePreview;
        private string _imageUploadStatus = string.Empty;
        private Xamarin.Forms.Color _imageUploadStatusColor = Xamarin.Forms.Color.Blue;

        public string[] FuelTypes { get; } = { "Gasoline", "Diesel", "Electric", "Hybrid" };
        public string[] Transmissions { get; } = { "Automatic", "Manual", "CVT" };

        public string Make
        {
            get => _make;
            set => SetProperty(ref _make, value);
        }

        public string Model
        {
            get => _model;
            set => SetProperty(ref _model, value);
        }

        public string Year
        {
            get => _year;
            set => SetProperty(ref _year, value);
        }

        public string Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        public string Color
        {
            get => _color;
            set => SetProperty(ref _color, value);
        }

        public string ImageName
        {
            get => _imageName;
            set => SetProperty(ref _imageName, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string Mileage
        {
            get => _mileage;
            set => SetProperty(ref _mileage, value);
        }

        public int FuelTypeIndex
        {
            get => _fuelTypeIndex;
            set => SetProperty(ref _fuelTypeIndex, value);
        }

        public int TransmissionIndex
        {
            get => _transmissionIndex;
            set => SetProperty(ref _transmissionIndex, value);
        }

        public string SellerPhone
        {
            get => _sellerPhone;
            set => SetProperty(ref _sellerPhone, value);
        }

        public string SellerEmail
        {
            get => _sellerEmail;
            set => SetProperty(ref _sellerEmail, value);
        }

        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

        public ImageSource? ImagePreview
        {
            get => _imagePreview;
            set => SetProperty(ref _imagePreview, value);
        }

        public string ImageUploadStatus
        {
            get => _imageUploadStatus;
            set => SetProperty(ref _imageUploadStatus, value);
        }

        public Xamarin.Forms.Color ImageUploadStatusColor
        {
            get => _imageUploadStatusColor;
            set => SetProperty(ref _imageUploadStatusColor, value);
        }

        public Command SaveCommand { get; }
        public Command TakePhotoCommand { get; }
        public Command PickImageCommand { get; }

        public EditCarPageViewModel(int? carId = null)
        {
            _carId = carId;
            SaveCommand = new Command(async () => await SaveCarAsync(), () => !IsBusy);
            TakePhotoCommand = new Command(async () => await TakePhotoAsync());
            PickImageCommand = new Command(async () => await PickImageAsync());
        }

        public async Task LoadCarAsync()
        {
            if (!SessionService.Instance.IsAdmin)
            {
                var navigation = Application.Current.MainPage as NavigationPage;
                if (navigation?.CurrentPage != null)
                {
                    await navigation.CurrentPage.DisplayAlert("Access Denied", "Only admins may edit cars.", "OK");
                    await navigation.CurrentPage.Navigation.PopAsync();
                }
                return;
            }

            await ServiceLocator.InitializeAsync();
            var repo = ServiceLocator.CarRepository;
            if (repo == null) return;

            if (_carId.HasValue)
            {
                var existing = await repo.GetCarByIdAsync(_carId.Value);
                if (existing == null)
                {
                    var navigation = Application.Current.MainPage as NavigationPage;
                    if (navigation?.CurrentPage != null)
                    {
                        await navigation.CurrentPage.DisplayAlert("Not found", "Car no longer exists.", "OK");
                        await navigation.CurrentPage.Navigation.PopAsync();
                    }
                    return;
                }
                _car = existing;
            }

            Make = _car.Make;
            Model = _car.Model;
            Year = _car.Year == 0 ? "" : _car.Year.ToString();
            Price = _car.Price == 0 ? "" : _car.Price.ToString(CultureInfo.InvariantCulture);
            Color = _car.Color ?? string.Empty;
            ImageName = _car.ImageName ?? string.Empty;
            Description = _car.Description ?? string.Empty;
            Mileage = _car.Mileage ?? string.Empty;
            SellerPhone = _car.SellerPhone ?? string.Empty;
            SellerEmail = _car.SellerEmail ?? string.Empty;
            IsActive = _car.IsActive;

            // Set Fuel Type picker
            if (!string.IsNullOrWhiteSpace(_car.FuelType))
            {
                var fuelIndex = Array.IndexOf(FuelTypes, _car.FuelType);
                if (fuelIndex >= 0)
                {
                    FuelTypeIndex = fuelIndex;
                }
            }

            // Set Transmission picker
            if (!string.IsNullOrWhiteSpace(_car.Transmission))
            {
                var transIndex = Array.IndexOf(Transmissions, _car.Transmission);
                if (transIndex >= 0)
                {
                    TransmissionIndex = transIndex;
                }
            }

            // Show image preview if exists
            if (!string.IsNullOrWhiteSpace(_car.ImageName))
            {
                await ServiceLocator.InitializeAsync();
                var config = ServiceLocator.Configuration;
                if (config != null && config.UseRemoteImages && !string.IsNullOrWhiteSpace(config.ImageBaseUrl))
                {
                    ImagePreview = ImageSource.FromUri(new Uri($"{config.ImageBaseUrl}images/cars/{_car.ImageName}"));
                }
                else
                {
                    ImagePreview = _car.ImageName;
                }
            }
        }

        private async Task SaveCarAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            if (!int.TryParse(Year, out var year))
            {
                await navigation.CurrentPage.DisplayAlert("Validation", "Enter a valid year.", "OK");
                return;
            }
            if (!decimal.TryParse(Price, out var price))
            {
                await navigation.CurrentPage.DisplayAlert("Validation", "Enter a valid price.", "OK");
                return;
            }

            try
            {
                IsBusy = true;
                SaveCommand.ChangeCanExecute();

                _car.Make = Make.Trim();
                _car.Model = Model.Trim();
                _car.Year = year;
                _car.Price = price;
                _car.Color = Color.Trim();
                _car.ImageName = ImageName.Trim();
                _car.Description = Description.Trim();
                _car.Mileage = Mileage.Trim();
                _car.FuelType = FuelTypeIndex >= 0 ? FuelTypes[FuelTypeIndex] : string.Empty;
                _car.Transmission = TransmissionIndex >= 0 ? Transmissions[TransmissionIndex] : string.Empty;
                _car.SellerPhone = SellerPhone.Trim();
                _car.SellerEmail = SellerEmail.Trim();
                _car.IsActive = IsActive;

                await ServiceLocator.InitializeAsync();
                var repo = ServiceLocator.CarRepository;
                if (repo == null) return;

                if (_carId.HasValue)
                {
                    await repo.UpdateCarAsync(_car);
                    await navigation.CurrentPage.DisplayAlert("Updated", "Car updated successfully.", "OK");
                }
                else
                {
                    await repo.InsertCarAsync(_car, SessionService.Instance.CurrentUser?.DisplayName);
                    await navigation.CurrentPage.DisplayAlert("Added", "Car added successfully.", "OK");
                }

                await navigation.CurrentPage.Navigation.PopAsync();
            }
            finally
            {
                IsBusy = false;
                SaveCommand.ChangeCanExecute();
            }
        }

        private async Task TakePhotoAsync()
        {
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();
                if (photo != null)
                {
                    await UploadImageFile(photo);
                }
            }
            catch (FeatureNotSupportedException)
            {
                var navigation = Application.Current.MainPage as NavigationPage;
                if (navigation?.CurrentPage != null)
                {
                    await navigation.CurrentPage.DisplayAlert("Not Supported", "Camera is not supported on this device.", "OK");
                }
            }
            catch (PermissionException)
            {
                var navigation = Application.Current.MainPage as NavigationPage;
                if (navigation?.CurrentPage != null)
                {
                    await navigation.CurrentPage.DisplayAlert("Permission Denied", "Camera permission is required.", "OK");
                }
            }
            catch (Exception ex)
            {
                var navigation = Application.Current.MainPage as NavigationPage;
                if (navigation?.CurrentPage != null)
                {
                    await navigation.CurrentPage.DisplayAlert("Error", $"Error taking photo: {ex.Message}", "OK");
                }
            }
        }

        private async Task PickImageAsync()
        {
            try
            {
                var photo = await MediaPicker.PickPhotoAsync();
                if (photo != null)
                {
                    await UploadImageFile(photo);
                }
            }
            catch (FeatureNotSupportedException)
            {
                var navigation = Application.Current.MainPage as NavigationPage;
                if (navigation?.CurrentPage != null)
                {
                    await navigation.CurrentPage.DisplayAlert("Not Supported", "Image picker is not supported on this device.", "OK");
                }
            }
            catch (PermissionException)
            {
                var navigation = Application.Current.MainPage as NavigationPage;
                if (navigation?.CurrentPage != null)
                {
                    await navigation.CurrentPage.DisplayAlert("Permission Denied", "Storage permission is required.", "OK");
                }
            }
            catch (Exception ex)
            {
                var navigation = Application.Current.MainPage as NavigationPage;
                if (navigation?.CurrentPage != null)
                {
                    await navigation.CurrentPage.DisplayAlert("Error", $"Error picking image: {ex.Message}", "OK");
                }
            }
        }

        private async Task UploadImageFile(FileResult photo)
        {
            if (photo == null) return;

            ImageUploadStatus = "Uploading image...";
            ImageUploadStatusColor = Xamarin.Forms.Color.Blue;

            try
            {
                await ServiceLocator.InitializeAsync();
                var config = ServiceLocator.Configuration;
                if (config == null || string.IsNullOrWhiteSpace(config.ImageBaseUrl))
                {
                    ImageUploadStatus = "Image upload URL not configured. Please set Images.BaseUrl in config.json";
                    ImageUploadStatusColor = Xamarin.Forms.Color.Red;
                    return;
                }

                using var stream = await photo.OpenReadAsync();
                using var content = new MultipartFormDataContent();
                using var streamContent = new StreamContent(stream);
                content.Add(streamContent, "image", photo.FileName);

                var uploadUrl = $"{config.ImageBaseUrl.TrimEnd('/')}/api/upload-image";
                using var httpClient = new HttpClient();
                var response = await httpClient.PostAsync(uploadUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = Newtonsoft.Json.JsonConvert.DeserializeObject<UploadResult>(json);
                    if (result != null && !string.IsNullOrWhiteSpace(result.fileName))
                    {
                        _car.ImageName = result.fileName;
                        ImageName = result.fileName;
                        ImageUploadStatus = "Image uploaded successfully!";
                        ImageUploadStatusColor = Xamarin.Forms.Color.Green;

                        // Update preview
                        if (config.UseRemoteImages)
                        {
                            ImagePreview = ImageSource.FromUri(new Uri($"{config.ImageBaseUrl}images/cars/{result.fileName}"));
                        }
                        else
                        {
                            ImagePreview = result.fileName;
                        }
                    }
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ImageUploadStatus = $"Upload failed: {error}";
                    ImageUploadStatusColor = Xamarin.Forms.Color.Red;
                }
            }
            catch (Exception ex)
            {
                ImageUploadStatus = $"Error: {ex.Message}";
                ImageUploadStatusColor = Xamarin.Forms.Color.Red;
            }
        }

        private class UploadResult
        {
            public string? fileName { get; set; }
            public string? message { get; set; }
        }
    }
}

