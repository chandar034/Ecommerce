namespace Ecommerce.Model
{
    public class UserRole
    {
        public int RoleId { get; set; }
        public Role? Role { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }

    }
}

//creating maany to many relationship with user and role so we use UserRole for this purpose 