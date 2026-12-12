using System;

namespace CreditFLow.Domain.Entities.Auth
{
    public class User : BaseEntity
    {
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}
