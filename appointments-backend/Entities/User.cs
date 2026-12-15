using appointments_backend.Entities.Base;

namespace appointments_backend.Models
{
    public sealed class User : AuditableEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty!;
        public string Username { get; set; } = string.Empty!;
        public string Password { get; set; } = string.Empty!;
        public bool IsAdmin { get; set; } 
        
        public User Register(
            string name, 
            string username, 
            string password,
            bool isAdmin)
        {
            return new User
            {
                Id = Guid.NewGuid(),
                Name = name,
                Username = username,
                Password = password,
                IsAdmin = isAdmin
            };
        }
    }
}
