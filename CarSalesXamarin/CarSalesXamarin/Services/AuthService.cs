using System;
using System.Threading.Tasks;
using CarSalesXamarin.Models;

namespace CarSalesXamarin.Services
{
    public class AuthService
    {
        private readonly MySqlDataService _dataService;

        public AuthService(MySqlDataService dataService)
        {
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
        }

        public async Task<(bool Success, string? Error)> LoginAsync(string identifier, string password)
        {
            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
            {
                return (false, "Please enter both username/email and password.");
            }

            const string sql = @"SELECT Id, UserName, Email, PasswordPlain, DisplayName, Role, IsActive, CreatedAt
                                 FROM MobileUsers
                                 WHERE UserName = @Id OR Email = @Id
                                 LIMIT 1;";

            var user = await _dataService.QuerySingleOrDefaultAsync<MobileUser>(sql, new { Id = identifier.Trim() }).ConfigureAwait(false);
            if (user == null || !user.IsActive)
            {
                return (false, "Account not found or inactive.");
            }

            if (!string.Equals(user.PasswordPlain, password, StringComparison.Ordinal))
            {
                return (false, "Invalid credentials.");
            }

            SessionService.Instance.SetUser(user.ToApplicationUser());
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> RegisterAsync(string username, string email, string displayName, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return (false, "All fields are required.");
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                return (false, "Passwords do not match.");
            }

            const string conflictSql = @"SELECT COUNT(*) FROM MobileUsers WHERE UserName=@UserName OR Email=@Email;";
            var conflicts = await _dataService.QuerySingleOrDefaultAsync<int>(conflictSql, new { UserName = username.Trim(), Email = email.Trim() }).ConfigureAwait(false);
            if (conflicts > 0)
            {
                return (false, "Username or email already exists.");
            }

            const string insertSql = @"INSERT INTO MobileUsers (UserName, Email, PasswordPlain, DisplayName, Role)
                                       VALUES (@UserName, @Email, @Password, @DisplayName, 'User');";
            await _dataService.ExecuteAsync(insertSql, new
            {
                UserName = username.Trim(),
                Email = email.Trim(),
                Password = password,
                DisplayName = string.IsNullOrWhiteSpace(displayName) ? username.Trim() : displayName.Trim()
            }).ConfigureAwait(false);

            return (true, null);
        }

        public async Task<(bool Success, string? Error)> ResetPasswordAsync(string email, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword))
            {
                return (false, "Email and password are required.");
            }

            const string sql = @"UPDATE MobileUsers SET PasswordPlain=@Password WHERE Email=@Email;";
            var rows = await _dataService.ExecuteAsync(sql, new { Password = newPassword, Email = email.Trim() }).ConfigureAwait(false);
            return rows > 0 ? (true, null) : (false, "No account found for that email.");
        }
    }
}
