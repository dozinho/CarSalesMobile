using System.Threading.Tasks;
using CarSalesXamarin.ViewModels;
using Xamarin.Forms;

namespace CarSalesXamarin.Views
{
    public partial class AdminUsersPage : ContentPage
    {
        private readonly AdminUsersPageViewModel _viewModel;

        public AdminUsersPage()
        {
            InitializeComponent();
            _viewModel = new AdminUsersPageViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadUsersAsync();
        }

        private void OnRefreshClicked(object sender, System.EventArgs e)
        {
            SearchEntry.Text = string.Empty;
            _viewModel.SearchText = string.Empty;
            _viewModel.RefreshCommand.Execute(null);
        }

        private void OnSearchClicked(object sender, System.EventArgs e)
        {
            _viewModel.SearchText = SearchEntry.Text?.Trim() ?? string.Empty;
            _viewModel.SearchCommand.Execute(null);
        }

        private void OnActivateClicked(object sender, System.EventArgs e)
        {
            _viewModel.ActivateCommand.Execute(null);
        }

        private void OnDeactivateClicked(object sender, System.EventArgs e)
        {
            _viewModel.DeactivateCommand.Execute(null);
        }

        private void OnDeleteClicked(object sender, System.EventArgs e)
        {
            _viewModel.DeleteCommand.Execute(null);
        }

        private void OnUserActivateClicked(object sender, System.EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is string userId)
            {
                _viewModel.UserActivateCommand.Execute(userId);
            }
        }

        private void OnUserDeactivateClicked(object sender, System.EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is string userId)
            {
                _viewModel.UserDeactivateCommand.Execute(userId);
            }
        }
    }
}

