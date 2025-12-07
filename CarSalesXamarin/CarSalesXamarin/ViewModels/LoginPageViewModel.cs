using System;
using System.Threading.Tasks;
using CarSalesXamarin.Services;
using Xamarin.Forms;

namespace CarSalesXamarin.ViewModels
{
    public class LoginPageViewModel : BaseViewModel
    {
        private AuthService? _authService;
        private string _identifier = string.Empty;
        private string _password = string.Empty;

        public string Identifier
        {
            get => _identifier;
            set => SetProperty(ref _identifier, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public Command LoginCommand { get; }
        public Command RegisterCommand { get; }
        public Command ForgotPasswordCommand { get; }

        public LoginPageViewModel()
        {
            LoginCommand = new Command(async () => await PerformLoginAsync(), () => !IsBusy);
            RegisterCommand = new Command(async () => await NavigateToRegisterAsync());
            ForgotPasswordCommand = new Command(async () => await HandleForgotPasswordAsync());
        }

        public async Task InitializeAsync()
        {
            if (ServiceLocator.DataService != null)
            {
                _authService ??= new AuthService(ServiceLocator.DataService);
                return;
            }

            await ServiceLocator.InitializeAsync();
            _authService = new AuthService(ServiceLocator.DataService!);
        }

        private async Task PerformLoginAsync()
        {
            try
            {
                IsBusy = true;
                LoginCommand.ChangeCanExecute();
                StatusMessage = string.Empty;

                await InitializeAsync();

                var identifier = Identifier.Trim();
                var password = Password;

                if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
                {
                    StatusMessage = "Please enter username/email and password.";
                    return;
                }

                var result = await _authService!.LoginAsync(identifier, password);
                if (result.Success)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        Application.Current.MainPage = new NavigationPage(new MainPage());
                    });
                }
                else
                {
                    StatusMessage = result.Error ?? "Login failed.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Login failed: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
                LoginCommand.ChangeCanExecute();
            }
        }

        private async Task NavigateToRegisterAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage != null)
            {
                await navigation.CurrentPage.Navigation.PushAsync(new Views.RegisterPage());
            }
        }

        private async Task HandleForgotPasswordAsync()
        {
            var navigation = Application.Current.MainPage as NavigationPage;
            if (navigation?.CurrentPage == null) return;

            var email = await navigation.CurrentPage.DisplayPromptAsync("Reset Password", "Enter your account email:");
            if (string.IsNullOrWhiteSpace(email))
            {
                return;
            }

            var newPassword = await navigation.CurrentPage.DisplayPromptAsync("Reset Password", "Enter a new password:", "Reset", "Cancel", "", -1, Keyboard.Text);
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return;
            }

            try
            {
                IsBusy = true;
                await InitializeAsync();
                var result = await _authService!.ResetPasswordAsync(email, newPassword);
                StatusMessage = result.Success ? "Password updated. Please log in." : result.Error ?? "Unable to reset password.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Reset failed: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}

