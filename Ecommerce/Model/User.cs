using System.Globalization;

namespace Ecommerce.Model
{
    public class User
    {
        public int UserId { get; set; }

        public string UserName { get; set; } = String.Empty;

        public string Email { get; set; } = String.Empty;

        public string? Password { get; set; } = string.Empty;

        public ICollection<UserRole>? UserRoles { get; set; }
    }
}
