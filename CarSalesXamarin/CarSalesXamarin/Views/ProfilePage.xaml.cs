using CarSalesXamarin.ViewModels;
using Xamarin.Forms;

namespace CarSalesXamarin.Views
{
    public partial class ProfilePage : ContentPage
    {
        private readonly ProfilePageViewModel _viewModel;

        public ProfilePage()
        {
            InitializeComponent();
            _viewModel = new ProfilePageViewModel();
            BindingContext = _viewModel;
        }

        private void OnLogoutClicked(object sender, System.EventArgs e)
        {
            _viewModel.LogoutCommand.Execute(null);
        }
    }
}



