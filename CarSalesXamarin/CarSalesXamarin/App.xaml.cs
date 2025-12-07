using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using CarSalesXamarin.Views;
using CarSalesXamarin.Services;

namespace CarSalesXamarin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new LoginPage());
        }

        protected override void OnStart()
        {
            _ = ServiceLocator.InitializeAsync();
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
