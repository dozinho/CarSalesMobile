using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace CarSalesXamarin.Services
{
    public class ConfigurationService
    {
        private const string EmbeddedResourceName = "CarSalesXamarin.config.json";
        private JObject? _root;

        public string ConnectionString { get; private set; } = string.Empty;
        public string ImageBaseUrl { get; private set; } = string.Empty;
        public bool UseRemoteImages { get; private set; } = true;

        public async Task InitializeAsync()
        {
            if (_root != null)
            {
                return;
            }

            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(EmbeddedResourceName)
                ?? throw new FileNotFoundException($"Embedded resource '{EmbeddedResourceName}' not found. Ensure config.json Build Action is EmbeddedResource.");

            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync().ConfigureAwait(false);
            _root = JObject.Parse(json);

            var section = _root["MySql"] ?? throw new InvalidDataException("Missing 'MySql' section in config.json.");

            var server = section.Value<string>("Server") ?? "localhost";
            var database = section.Value<string>("Database") ?? "car_sales_unified_db";
            var user = section.Value<string>("User") ?? "cars_unified";
            var password = section.Value<string>("Password") ?? string.Empty;
            var port = section.Value<int?>("Port") ?? 3306;
            var sslMode = section.Value<string>("SslMode") ?? "Preferred";
            var allowPublicKeyRetrieval = section.Value<bool?>("AllowPublicKeyRetrieval") ?? false;

            ConnectionString = $"Server={server};Database={database};User={user};Password={password};Port={port};SslMode={sslMode};";
            if (allowPublicKeyRetrieval)
            {
                ConnectionString += "AllowPublicKeyRetrieval=True;";
            }

            var images = _root["Images"];
            if (images != null)
            {
                var baseUrl = images.Value<string>("BaseUrl") ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(baseUrl) && !baseUrl.EndsWith("/"))
                {
                    baseUrl += "/";
                }
                ImageBaseUrl = baseUrl;
                UseRemoteImages = images.Value<bool?>("UseRemote") ?? true;
            }
        }
    }
}

