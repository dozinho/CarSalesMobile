using System.Threading.Tasks;
using CarSalesXamarin.ViewModels;
using Xamarin.Forms;

namespace CarSalesXamarin.Views
{
    public partial class RegisterPage : ContentPage
    {
        private readonly RegisterPageViewModel _viewModel;

        public RegisterPage()
        {
            InitializeComponent();
            _viewModel = new RegisterPageViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.InitializeAsync();
        }

        private void OnRegisterClicked(object sender, System.EventArgs e)
        {
            _viewModel.Username = UsernameEntry.Text?.Trim() ?? string.Empty;
            _viewModel.Email = EmailEntry.Text?.Trim() ?? string.Empty;
            _viewModel.DisplayName = DisplayNameEntry.Text?.Trim() ?? string.Empty;
            _viewModel.Password = PasswordEntry.Text ?? string.Empty;
            _viewModel.ConfirmPassword = ConfirmPasswordEntry.Text ?? string.Empty;
            _viewModel.RegisterCommand.Execute(null);
        }
    }
}

