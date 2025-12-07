using System;
using System.Threading.Tasks;
using CarSalesXamarin.Services;
using Xamarin.Forms;

namespace CarSalesXamarin.ViewModels
{
    public class RegisterPageViewModel : BaseViewModel
    {
        private AuthService? _authService;
        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _displayName = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string DisplayName
        {
            get => _displayName;
            set => SetProperty(ref _displayName, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public Command RegisterCommand { get; }

        public RegisterPageViewModel()
        {
            RegisterCommand = new Command(async () => await PerformRegisterAsync(), () => !IsBusy);
        }

        public async Task InitializeAsync()
        {
            if (ServiceLocator.DataService == null)
            {
                await ServiceLocator.InitializeAsync();
            }

            _authService ??= new AuthService(ServiceLocator.DataService!);
        }

        private async Task PerformRegisterAsync()
        {
            try
            {
                IsBusy = true;
                RegisterCommand.ChangeCanExecute();
                StatusMessage = string.Empty;

                await InitializeAsync();

                var username = Username.Trim();
                var email = Email.Trim();
                var displayName = DisplayName.Trim();
                var password = Password;
                var confirm = ConfirmPassword;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || 
                    string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirm))
                {
                    StatusMessage = "Please fill in all required fields.";
                    return;
                }

                if (password != confirm)
                {
                    StatusMessage = "Passwords do not match.";
                    return;
                }

                var result = await _authService!.RegisterAsync(username, email, displayName, password, confirm);
                if (result.Success)
                {
                    StatusMessage = "Account created. Please log in.";
                    var navigation = Application.Current.MainPage as NavigationPage;
                    if (navigation?.CurrentPage != null)
                    {
                        await navigation.CurrentPage.Navigation.PopAsync();
                    }
                }
                else
                {
                    StatusMessage = result.Error ?? "Registration failed.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Registration failed: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
                RegisterCommand.ChangeCanExecute();
            }
        }
    }
}




