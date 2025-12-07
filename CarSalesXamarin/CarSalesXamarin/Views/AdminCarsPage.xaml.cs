using System.Threading.Tasks;
using CarSalesXamarin.ViewModels;
using Xamarin.Forms;

namespace CarSalesXamarin.Views
{
    public partial class AdminCarsPage : ContentPage
    {
        private readonly AdminCarsPageViewModel _viewModel;

        public AdminCarsPage()
        {
            InitializeComponent();
            _viewModel = new AdminCarsPageViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadCarsAsync();
        }

        private void OnRefreshClicked(object sender, System.EventArgs e)
        {
            _viewModel.RefreshCommand.Execute(null);
        }

        private void OnSoftDeleteClicked(object sender, System.EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                _viewModel.SoftDeleteCommand.Execute(id);
            }
        }

        private void OnHardDeleteClicked(object sender, System.EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                _viewModel.HardDeleteCommand.Execute(id);
            }
        }

        private void OnBulkSoftDeleteClicked(object sender, System.EventArgs e)
        {
            _viewModel.BulkSoftDeleteCommand.Execute(null);
        }

        private void OnBulkHardDeleteClicked(object sender, System.EventArgs e)
        {
            _viewModel.BulkHardDeleteCommand.Execute(null);
        }

        private void OnEditClicked(object sender, System.EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                _viewModel.EditCommand.Execute(id);
            }
        }

        private void OnRestoreClicked(object sender, System.EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                _viewModel.RestoreCommand.Execute(id);
            }
        }

        private void OnBulkRestoreClicked(object sender, System.EventArgs e)
        {
            _viewModel.BulkRestoreCommand.Execute(null);
        }
    }
}

