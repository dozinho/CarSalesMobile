using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarSalesXamarin.Models;

namespace CarSalesXamarin.Services
{
    public class CarRepository
    {
        private readonly MySqlDataService _dataService;

        public CarRepository(MySqlDataService dataService)
        {
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
        }

        public Task<IEnumerable<Car>> GetCarsAsync(string? search = null, string? filter = null, bool includeInactive = false)
        {
            var sb = new StringBuilder();
            sb.Append("SELECT * FROM Cars WHERE 1=1");

            if (!includeInactive)
            {
                sb.Append(" AND IsActive = 1");
            }

            var parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                sb.Append(" AND (LOWER(Make) LIKE @Search OR LOWER(Model) LIKE @Search OR Year LIKE @SearchRaw)");
                parameters["@Search"] = $"%{search.ToLowerInvariant()}%";
                parameters["@SearchRaw"] = $"%{search}%";
            }

            if (!string.IsNullOrWhiteSpace(filter))
            {
                switch (filter)
                {
                    case "Under $30K":
                        sb.Append(" AND Price < 30000");
                        break;
                    case "2022+":
                        sb.Append(" AND Year >= 2022");
                        break;
                    case "Luxury":
                        sb.Append(" AND (Make IN ('BMW','Tesla') OR Price > 40000)");
                        break;
                    case "Electric":
                        sb.Append(" AND FuelType = 'Electric'");
                        break;
                    case "Gasoline":
                        sb.Append(" AND FuelType = 'Gasoline'");
                        break;
                }
            }

            sb.Append(" ORDER BY CreatedDate DESC");

            return _dataService.QueryAsync<Car>(sb.ToString(), parameters);
        }

        public Task<Car?> GetCarByIdAsync(int id)
        {
            const string sql = "SELECT * FROM Cars WHERE Id=@Id LIMIT 1;";
            return _dataService.QuerySingleOrDefaultAsync<Car>(sql, new { Id = id });
        }

        public Task<int> InsertCarAsync(Car car, string? createdBy)
        {
            const string sql = @"
INSERT INTO Cars
    (Make, Model, Year, Price, Color, ImageName, Description, Mileage, FuelType,
     Transmission, SellerPhone, SellerEmail, CreatedDate, UpdatedDate, CreatedBy, IsActive, ApplicationUserId)
VALUES
    (@Make, @Model, @Year, @Price, @Color, @ImageName, @Description, @Mileage, @FuelType,
     @Transmission, @SellerPhone, @SellerEmail, UTC_TIMESTAMP(), NULL, @CreatedBy, 1, NULL);";

            return _dataService.ExecuteAsync(sql, new
            {
                car.Make,
                car.Model,
                car.Year,
                car.Price,
                car.Color,
                car.ImageName,
                car.Description,
                car.Mileage,
                car.FuelType,
                car.Transmission,
                car.SellerPhone,
                car.SellerEmail,
                CreatedBy = createdBy ?? SessionService.Instance.DisplayName
            });
        }

        public Task<int> UpdateCarAsync(Car car)
        {
            const string sql = @"
UPDATE Cars SET
    Make=@Make,
    Model=@Model,
    Year=@Year,
    Price=@Price,
    Color=@Color,
    ImageName=@ImageName,
    Description=@Description,
    Mileage=@Mileage,
    FuelType=@FuelType,
    Transmission=@Transmission,
    SellerPhone=@SellerPhone,
    SellerEmail=@SellerEmail,
    UpdatedDate=UTC_TIMESTAMP(),
    IsActive=@IsActive
WHERE Id=@Id;";

            return _dataService.ExecuteAsync(sql, car);
        }

        public Task<int> SoftDeleteAsync(int id)
        {
            const string sql = "UPDATE Cars SET IsActive=0, UpdatedDate=UTC_TIMESTAMP() WHERE Id=@Id;";
            return _dataService.ExecuteAsync(sql, new { Id = id });
        }

        public Task<int> HardDeleteAsync(int id)
        {
            const string sql = "DELETE FROM Cars WHERE Id=@Id;";
            return _dataService.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<int> BulkHardDeleteAsync(IEnumerable<int> ids)
        {
            var idList = ids.ToList();
            if (!idList.Any()) return 0;

            var count = 0;
            foreach (var id in idList)
            {
                count += await HardDeleteAsync(id).ConfigureAwait(false);
            }
            return count;
        }

        public Task<int> RestoreAsync(int id)
        {
            const string sql = "UPDATE Cars SET IsActive=1, UpdatedDate=UTC_TIMESTAMP() WHERE Id=@Id;";
            return _dataService.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<int> BulkRestoreAsync(IEnumerable<int> ids)
        {
            var idList = ids.ToList();
            if (!idList.Any()) return 0;

            var count = 0;
            foreach (var id in idList)
            {
                count += await RestoreAsync(id).ConfigureAwait(false);
            }
            return count;
        }

        public async Task<int> GetTotalCarsCountAsync(bool includeInactive = false)
        {
            var sql = includeInactive 
                ? "SELECT COUNT(*) FROM Cars;" 
                : "SELECT COUNT(*) FROM Cars WHERE IsActive = 1;";
            return await _dataService.QuerySingleOrDefaultAsync<int>(sql).ConfigureAwait(false);
        }
    }
}

