using System.Threading.Tasks;

namespace CarSalesXamarin.Services
{
    public static class ServiceLocator
    {
        private static readonly object Locker = new();
        private static Task? _initializationTask;

        public static ConfigurationService? Configuration { get; private set; }
        public static MySqlDataService? DataService { get; private set; }
        public static CarRepository? CarRepository { get; private set; }
        public static AdminUserRepository? AdminUserRepository { get; private set; }

        public static Task InitializeAsync()
        {
            lock (Locker)
            {
                if (_initializationTask == null)
                {
                    _initializationTask = InitializeInternalAsync();
                }
                return _initializationTask;
            }
        }

        private static async Task InitializeInternalAsync()
        {
            Configuration = new ConfigurationService();
            await Configuration.InitializeAsync().ConfigureAwait(false);

            DataService = new MySqlDataService(Configuration.ConnectionString);
            CarRepository = new CarRepository(DataService);
            AdminUserRepository = new AdminUserRepository(DataService);
        }
    }
}

