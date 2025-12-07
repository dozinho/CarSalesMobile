using System.Collections.Generic;
using System.Threading.Tasks;
using CarSalesXamarin.Models;

namespace CarSalesXamarin.Services
{
    public class AdminUserRepository
    {
        private readonly MySqlDataService _dataService;

        public AdminUserRepository(MySqlDataService dataService)
        {
            _dataService = dataService;
        }

        public Task<IEnumerable<ApplicationUser>> GetUsersAsync(string? search = null)
        {
            var sql = @"SELECT Id, UserName, NormalizedUserName, Email, NormalizedEmail,
                               DisplayName, Role, IsActive, CreatedAt
                        FROM AspNetUsers";
            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += " WHERE LOWER(UserName) LIKE @Search OR LOWER(Email) LIKE @Search";
                return _dataService.QueryAsync<ApplicationUser>(sql, new { Search = $"%{search.ToLowerInvariant()}%" });
            }

            sql += " ORDER BY UserName ASC";
            return _dataService.QueryAsync<ApplicationUser>(sql);
        }

        public async Task DeactivateUsersAsync(IEnumerable<ApplicationUser> users)
        {
            const string sql = "UPDATE AspNetUsers SET IsActive=0 WHERE Id=@Id;";
            const string mobileSql = "UPDATE MobileUsers SET IsActive=0 WHERE UserName=@UserName OR Email=@Email;";

            foreach (var user in users)
            {
                await _dataService.ExecuteAsync(sql, new { user.Id }).ConfigureAwait(false);
                await _dataService.ExecuteAsync(mobileSql, new { user.UserName, user.Email }).ConfigureAwait(false);
            }
        }

        public async Task ActivateUsersAsync(IEnumerable<ApplicationUser> users)
        {
            const string sql = "UPDATE AspNetUsers SET IsActive=1 WHERE Id=@Id;";
            const string mobileSql = "UPDATE MobileUsers SET IsActive=1 WHERE UserName=@UserName OR Email=@Email;";

            foreach (var user in users)
            {
                await _dataService.ExecuteAsync(sql, new { user.Id }).ConfigureAwait(false);
                await _dataService.ExecuteAsync(mobileSql, new { user.UserName, user.Email }).ConfigureAwait(false);
            }
        }

        public async Task DeleteUsersAsync(IEnumerable<ApplicationUser> users)
        {
            const string sql = "DELETE FROM AspNetUsers WHERE Id=@Id;";
            const string mobileSql = "DELETE FROM MobileUsers WHERE UserName=@UserName OR Email=@Email;";

            foreach (var user in users)
            {
                await _dataService.ExecuteAsync(sql, new { user.Id }).ConfigureAwait(false);
                await _dataService.ExecuteAsync(mobileSql, new { user.UserName, user.Email }).ConfigureAwait(false);
            }
        }
    }
}

