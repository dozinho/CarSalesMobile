using System;

namespace CarSalesXamarin.Models
{
    public class MobileUser
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordPlain { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        public ApplicationUser ToApplicationUser()
        {
            return new ApplicationUser
            {
                Id = Id.ToString(),
                UserName = UserName,
                Email = Email,
                DisplayName = DisplayName,
                Role = string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase)
                    ? (int)UserRole.Admin
                    : (int)UserRole.User,
                IsActive = IsActive,
                CreatedAt = CreatedAt == default ? DateTime.Now : CreatedAt
            };
        }
    }
}






