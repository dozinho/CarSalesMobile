using Xamarin.Forms;

namespace CarSalesXamarin.Views
{
    public partial class AdminDashboardPage : TabbedPage
    {
        public AdminDashboardPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (!Services.SessionService.Instance.IsAdmin)
            {
                Application.Current.MainPage = new NavigationPage(new LoginPage());
            }
        }
    }
}






