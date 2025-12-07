using System;
using System.Threading.Tasks;
using CarSalesXamarin.ViewModels;
using Xamarin.Forms;

namespace CarSalesXamarin.Views
{
    public partial class LoginPage : ContentPage
    {
        private readonly LoginPageViewModel _viewModel;

        public LoginPage()
        {
            InitializeComponent();
            _viewModel = new LoginPageViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.InitializeAsync();
        }

        private void OnLoginClicked(object sender, EventArgs e)
        {
            _viewModel.Identifier = IdentifierEntry.Text?.Trim() ?? string.Empty;
            _viewModel.Password = PasswordEntry.Text ?? string.Empty;
            _viewModel.LoginCommand.Execute(null);
        }

        private void OnRegisterClicked(object sender, EventArgs e)
        {
            _viewModel.RegisterCommand.Execute(null);
        }

        private void OnForgotPasswordClicked(object sender, EventArgs e)
        {
            _viewModel.ForgotPasswordCommand.Execute(null);
        }
    }
}

