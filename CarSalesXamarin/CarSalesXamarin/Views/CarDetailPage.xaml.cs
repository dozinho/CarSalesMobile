using System.Threading.Tasks;
using CarSalesXamarin.ViewModels;
using Xamarin.Forms;

namespace CarSalesXamarin.Views
{
    public partial class CarDetailPage : ContentPage
    {
        private readonly CarDetailPageViewModel _viewModel;

        public CarDetailPage(int carId)
        {
            InitializeComponent();
            _viewModel = new CarDetailPageViewModel(carId);
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadCarAsync();
        }

        private void OnCallSeller(object sender, System.EventArgs e)
        {
            _viewModel.CallSellerCommand.Execute(null);
        }

        private void OnEmailSeller(object sender, System.EventArgs e)
        {
            _viewModel.EmailSellerCommand.Execute(null);
        }

        private void OnEditClicked(object sender, System.EventArgs e)
        {
            _viewModel.EditCommand.Execute(null);
        }

        private void OnDeleteClicked(object sender, System.EventArgs e)
        {
            _viewModel.DeleteCommand.Execute(null);
        }
    }
}



