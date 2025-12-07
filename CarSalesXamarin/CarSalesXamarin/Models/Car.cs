using System;

namespace CarSalesXamarin.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public string? Color { get; set; }
        public string? ImageName { get; set; }
        public string? Description { get; set; }
        public string? Mileage { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public string? SellerPhone { get; set; }
        public string? SellerEmail { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public bool IsActive { get; set; }

        public string DisplayImage => string.IsNullOrWhiteSpace(ImageName) ? "camera_placeholder.png" : ImageName;
        public string FullName => $"{Make} {Model} ({Year})";
        public string DisplayName => $"{Make} {Model}";
        public string FormattedPrice => $"${Price:N0}";
        public string ImageUrl
        {
            get
            {
                // If remote images are disabled, use local drawable asset by filename.
                var cfg = Services.ServiceLocator.Configuration;
                if (cfg == null) return ImageName ?? string.Empty;

                if (!(cfg.UseRemoteImages))
                {
                    return string.IsNullOrWhiteSpace(ImageName) ? "camera_placeholder.png" : ImageName;
                }

                var baseUrl = cfg.ImageBaseUrl ?? "";
                if (string.IsNullOrWhiteSpace(baseUrl))
                {
                    return ImageName ?? string.Empty;
                }

                var relative = string.IsNullOrWhiteSpace(ImageName) ? "images/camera_placeholder.png" : $"images/cars/{ImageName}";
                return baseUrl + relative;
            }
        }
    }
}

