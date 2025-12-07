using System;
using System.Threading.Tasks;
using CarSalesXamarin.Models;

namespace CarSalesXamarin.Services
{
    public class UserRepository
    {
        private readonly MySqlDataService _dataService;

        public UserRepository(MySqlDataService dataService)
        {
            _dataService = dataService;
        }

        public Task<ApplicationUser?> FindByIdentifierAsync(string identifier)
        {
            var normalized = identifier?.Trim().ToUpperInvariant() ?? string.Empty;
            const string sql = @"SELECT Id, UserName, NormalizedUserName, Email, NormalizedEmail,
                                        DisplayName, Role, IsActive, CreatedAt, PasswordHash
                                 FROM AspNetUsers
                                 WHERE NormalizedUserName = @Normalized OR NormalizedEmail = @Normalized
                                 LIMIT 1;";
            return _dataService.QuerySingleOrDefaultAsync<ApplicationUser>(sql, new { Normalized = normalized });
        }

        public Task<ApplicationUser?> FindByEmailAsync(string email)
        {
            var normalized = email?.Trim().ToUpperInvariant() ?? string.Empty;
            const string sql = @"SELECT Id, UserName, NormalizedUserName, Email, NormalizedEmail,
                                        DisplayName, Role, IsActive, CreatedAt, PasswordHash
                                 FROM AspNetUsers
                                 WHERE NormalizedEmail = @Normalized
                                 LIMIT 1;";
            return _dataService.QuerySingleOrDefaultAsync<ApplicationUser>(sql, new { Normalized = normalized });
        }

        public async Task<(bool Success, string? Error)> InsertUserAsync(string username, string email, string displayName, string passwordHash)
        {
            var normalizedUserName = username.Trim().ToUpperInvariant();
            var normalizedEmail = email.Trim().ToUpperInvariant();

            const string conflictSql = @"SELECT COUNT(*) FROM AspNetUsers WHERE NormalizedUserName=@UserName OR NormalizedEmail=@Email;";
            var conflicts = await _dataService.QuerySingleOrDefaultAsync<int>(conflictSql, new { UserName = normalizedUserName, Email = normalizedEmail }).ConfigureAwait(false);
            if (conflicts > 0)
            {
                return (false, "Username or email already exists.");
            }

            var userId = Guid.NewGuid().ToString();
            var securityStamp = Guid.NewGuid().ToString();
            var concurrencyStamp = Guid.NewGuid().ToString();

            const string insertSql = @"
INSERT INTO AspNetUsers
    (Id, UserName, NormalizedUserName, Email, NormalizedEmail,
     EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp,
     PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount,
     Role, DisplayName, IsActive, CreatedAt)
VALUES
    (@Id, @UserName, @NormalizedUserName, @Email, @NormalizedEmail,
     1, @PasswordHash, @SecurityStamp, @ConcurrencyStamp,
     0, 0, 0, 0,
     @Role, @DisplayName, 1, UTC_TIMESTAMP());";

            await _dataService.ExecuteAsync(insertSql, new
            {
                Id = userId,
                UserName = username.Trim(),
                NormalizedUserName = normalizedUserName,
                Email = email.Trim(),
                NormalizedEmail = normalizedEmail,
                PasswordHash = passwordHash,
                SecurityStamp = securityStamp,
                ConcurrencyStamp = concurrencyStamp,
                Role = (int)UserRole.User,
                DisplayName = string.IsNullOrWhiteSpace(displayName) ? username.Trim() : displayName.Trim()
            }).ConfigureAwait(false);

            await EnsureRoleExistsAsync("USER", "User").ConfigureAwait(false);
            var roleId = await GetRoleIdAsync("USER").ConfigureAwait(false);
            if (!string.IsNullOrEmpty(roleId))
            {
                const string linkSql = @"INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@UserId, @RoleId);";
                await _dataService.ExecuteAsync(linkSql, new { UserId = userId, RoleId = roleId }).ConfigureAwait(false);
            }

            return (true, null);
        }

        public async Task<bool> UpdatePasswordAsync(string email, string newPasswordHash)
        {
            const string sql = @"UPDATE AspNetUsers SET PasswordHash=@PasswordHash, ConcurrencyStamp=@Stamp WHERE NormalizedEmail=@NormalizedEmail;";
            var normalized = email.Trim().ToUpperInvariant();
            var rows = await _dataService.ExecuteAsync(sql, new { PasswordHash = newPasswordHash, Stamp = Guid.NewGuid().ToString(), NormalizedEmail = normalized }).ConfigureAwait(false);
            return rows > 0;
        }

        private async Task EnsureRoleExistsAsync(string normalizedName, string displayName)
        {
            var roleId = await GetRoleIdAsync(normalizedName).ConfigureAwait(false);
            if (!string.IsNullOrEmpty(roleId))
            {
                return;
            }

            roleId = Guid.NewGuid().ToString();
            const string sql = @"INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) VALUES (@Id, @Name, @NormalizedName, @Stamp);";
            await _dataService.ExecuteAsync(sql, new
            {
                Id = roleId,
                Name = displayName,
                NormalizedName = normalizedName,
                Stamp = Guid.NewGuid().ToString()
            }).ConfigureAwait(false);
        }

        private Task<string?> GetRoleIdAsync(string normalizedName)
        {
            const string sql = @"SELECT Id FROM AspNetRoles WHERE NormalizedName=@Name LIMIT 1;";
            return _dataService.QuerySingleOrDefaultAsync<string>(sql, new { Name = normalizedName });
        }
    }
}






