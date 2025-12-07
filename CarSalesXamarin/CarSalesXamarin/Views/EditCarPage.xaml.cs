using System;
using System.Globalization;
using System.Threading.Tasks;
using CarSalesXamarin.ViewModels;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace CarSalesXamarin.Views
{
    public partial class EditCarPage : ContentPage
    {
        private readonly EditCarPageViewModel _viewModel;

        public EditCarPage(int? carId = null)
        {
            InitializeComponent();
            _viewModel = new EditCarPageViewModel(carId);
            BindingContext = _viewModel;
            
            // Bind ViewModel properties to UI
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.Make)) MakeEntry.Text = _viewModel.Make;
                if (e.PropertyName == nameof(_viewModel.Model)) ModelEntry.Text = _viewModel.Model;
                if (e.PropertyName == nameof(_viewModel.Year)) YearEntry.Text = _viewModel.Year;
                if (e.PropertyName == nameof(_viewModel.Price)) PriceEntry.Text = _viewModel.Price;
                if (e.PropertyName == nameof(_viewModel.Color)) ColorEntry.Text = _viewModel.Color;
                if (e.PropertyName == nameof(_viewModel.ImageName)) ImageEntry.Text = _viewModel.ImageName;
                if (e.PropertyName == nameof(_viewModel.Description)) DescriptionEditor.Text = _viewModel.Description;
                if (e.PropertyName == nameof(_viewModel.Mileage)) MileageEntry.Text = _viewModel.Mileage;
                if (e.PropertyName == nameof(_viewModel.FuelTypeIndex)) FuelPicker.SelectedIndex = _viewModel.FuelTypeIndex;
                if (e.PropertyName == nameof(_viewModel.TransmissionIndex)) TransmissionPicker.SelectedIndex = _viewModel.TransmissionIndex;
                if (e.PropertyName == nameof(_viewModel.SellerPhone)) SellerPhoneEntry.Text = _viewModel.SellerPhone;
                if (e.PropertyName == nameof(_viewModel.SellerEmail)) SellerEmailEntry.Text = _viewModel.SellerEmail;
                if (e.PropertyName == nameof(_viewModel.IsActive)) IsActiveSwitch.IsToggled = _viewModel.IsActive;
                if (e.PropertyName == nameof(_viewModel.ImagePreview)) ImagePreview.Source = _viewModel.ImagePreview;
                if (e.PropertyName == nameof(_viewModel.ImageUploadStatus))
                {
                    ImageUploadStatusLabel.Text = _viewModel.ImageUploadStatus;
                    ImageUploadStatusLabel.IsVisible = !string.IsNullOrEmpty(_viewModel.ImageUploadStatus);
                }
                if (e.PropertyName == nameof(_viewModel.ImageUploadStatusColor)) ImageUploadStatusLabel.TextColor = _viewModel.ImageUploadStatusColor;
            };
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadCarAsync();
            
            // Update UI from ViewModel
            MakeEntry.Text = _viewModel.Make;
            ModelEntry.Text = _viewModel.Model;
            YearEntry.Text = _viewModel.Year;
            PriceEntry.Text = _viewModel.Price;
            ColorEntry.Text = _viewModel.Color;
            ImageEntry.Text = _viewModel.ImageName;
            DescriptionEditor.Text = _viewModel.Description;
            MileageEntry.Text = _viewModel.Mileage;
            FuelPicker.SelectedIndex = _viewModel.FuelTypeIndex;
            TransmissionPicker.SelectedIndex = _viewModel.TransmissionIndex;
            SellerPhoneEntry.Text = _viewModel.SellerPhone;
            SellerEmailEntry.Text = _viewModel.SellerEmail;
            IsActiveSwitch.IsToggled = _viewModel.IsActive;
            ImagePreview.Source = _viewModel.ImagePreview;
            if (_viewModel.ImagePreview != null)
            {
                ImagePreview.IsVisible = true;
            }
        }

        private void OnSaveClicked(object sender, EventArgs e)
        {
            _viewModel.Make = MakeEntry.Text?.Trim() ?? string.Empty;
            _viewModel.Model = ModelEntry.Text?.Trim() ?? string.Empty;
            _viewModel.Year = YearEntry.Text ?? string.Empty;
            _viewModel.Price = PriceEntry.Text ?? string.Empty;
            _viewModel.Color = ColorEntry.Text?.Trim() ?? string.Empty;
            _viewModel.ImageName = ImageEntry.Text?.Trim() ?? string.Empty;
            _viewModel.Description = DescriptionEditor.Text?.Trim() ?? string.Empty;
            _viewModel.Mileage = MileageEntry.Text?.Trim() ?? string.Empty;
            _viewModel.FuelTypeIndex = FuelPicker.SelectedIndex;
            _viewModel.TransmissionIndex = TransmissionPicker.SelectedIndex;
            _viewModel.SellerPhone = SellerPhoneEntry.Text?.Trim() ?? string.Empty;
            _viewModel.SellerEmail = SellerEmailEntry.Text?.Trim() ?? string.Empty;
            _viewModel.IsActive = IsActiveSwitch.IsToggled;
            _viewModel.SaveCommand.Execute(null);
        }

        private void OnTakePhotoClicked(object sender, EventArgs e)
        {
            _viewModel.TakePhotoCommand.Execute(null);
        }

        private void OnPickImageClicked(object sender, EventArgs e)
        {
            _viewModel.PickImageCommand.Execute(null);
        }
    }
}

