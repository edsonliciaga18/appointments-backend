using appointments_backend.Entities.Base;
using appointments_backend.Enums;

namespace appointments_backend.Models
{
    public sealed class User : AuditableEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty!;
        public string Username { get; set; } = string.Empty!;
        public string Password { get; set; } = string.Empty!;
        public UserRoles Role { get; set; } 
        
        public User SignUp(
            string name, 
            string username, 
            string password,
            UserRoles role)
        {
            return new User
            {
                Id = Guid.NewGuid(),
                Name = name,
                Username = username,
                Password = password,
                Role = role
            };
        }
    }
}
