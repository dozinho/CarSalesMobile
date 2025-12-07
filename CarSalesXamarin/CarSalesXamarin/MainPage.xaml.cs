using System.Threading.Tasks;
using CarSalesXamarin.Services;
using CarSalesXamarin.ViewModels;
using CarSalesXamarin.Views;
using Xamarin.Forms;

namespace CarSalesXamarin
{
    public partial class MainPage : ContentPage
    {
        private readonly MainPageViewModel _viewModel;
        private ToolbarItem? _adminToolbarItem;

        public MainPage()
        {
            InitializeComponent();
            _viewModel = new MainPageViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.OnAppearingAsync();
            AddCarButton.IsVisible = _viewModel.ShowAddCarButton;
            UpdateAdminToolbar();
            UpdateFilterButtons();
        }

        private void OnSearchClicked(object sender, System.EventArgs e)
        {
            _ = _viewModel.LoadCarsAsync();
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            _viewModel.OnSearchTextChanged(e.NewTextValue);
        }

        private void OnFilterClicked(object sender, System.EventArgs e)
        {
            if (sender is Button button)
            {
                var filter = button.ClassId ?? "All";
                _viewModel.FilterCommand.Execute(filter);
                UpdateFilterButtons();
            }
        }

        private void OnCarSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0) return;
            var selected = e.CurrentSelection[0] as Models.Car;
            ((CollectionView)sender).SelectedItem = null;
            if (selected != null)
            {
                _viewModel.CarSelectedCommand.Execute(selected);
            }
        }

        private void OnAddCarClicked(object sender, System.EventArgs e)
        {
            _viewModel.AddCarCommand.Execute(null);
        }

        private void OnProfileClicked(object sender, System.EventArgs e)
        {
            _viewModel.ProfileCommand.Execute(null);
        }

        private void OnLogoutClicked(object sender, System.EventArgs e)
        {
            _viewModel.LogoutCommand.Execute(null);
        }

        private void OnAdminClicked(object sender, System.EventArgs e)
        {
            _viewModel.AdminCommand.Execute(null);
        }

        private void UpdateAdminToolbar()
        {
            if (_viewModel.ShowAdminToolbar)
            {
                if (_adminToolbarItem == null)
                {
                    _adminToolbarItem = new ToolbarItem
                    {
                        Text = "Admin"
                    };
                    _adminToolbarItem.Clicked += OnAdminClicked;
                }
                if (!ToolbarItems.Contains(_adminToolbarItem))
                {
                    ToolbarItems.Add(_adminToolbarItem);
                }
            }
            else
            {
                if (_adminToolbarItem != null && ToolbarItems.Contains(_adminToolbarItem))
                {
                    ToolbarItems.Remove(_adminToolbarItem);
                }
            }
        }

        private void UpdateFilterButtons()
        {
            var currentFilter = _viewModel.GetCurrentFilter();
            if (Content is StackLayout mainLayout && mainLayout.Children.Count > 1)
            {
                if (mainLayout.Children[1] is ScrollView filterScroll)
                {
                    if (filterScroll.Content is StackLayout filterContainer)
                    {
                        foreach (var child in filterContainer.Children)
                        {
                            if (child is Button btn)
                            {
                                var filterId = btn.ClassId ?? "All";
                                if (filterId == currentFilter)
                                {
                                    btn.BackgroundColor = Color.FromHex("#667eea");
                                    btn.TextColor = Color.White;
                                }
                                else
                                {
                                    btn.BackgroundColor = Color.White;
                                    btn.TextColor = Color.FromHex("#667eea");
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
