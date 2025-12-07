using CarSalesXamarin.Services;
using Xamarin.Forms;

namespace CarSalesXamarin.ViewModels
{
    public class ProfilePageViewModel : BaseViewModel
    {
        public string DisplayName => SessionService.Instance.DisplayName;
        public string Email => SessionService.Instance.CurrentUser?.Email ?? "Unknown";
        public string RoleDisplay => SessionService.Instance.IsAdmin ? "Role: Admin" : "Role: User";
        public string CreatedAt => SessionService.Instance.CurrentUser?.CreatedAt.ToString("f") ?? string.Empty;

        public Command LogoutCommand { get; }

        public ProfilePageViewModel()
        {
            LogoutCommand = new Command(PerformLogout);
        }

        private void PerformLogout()
        {
            SessionService.Instance.Logout();
            Application.Current.MainPage = new NavigationPage(new Views.LoginPage());
        }
    }
}




