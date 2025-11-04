using LojaVirtual_ECommerce.Domain.Common;
using System.Collections.Generic;

namespace LojaVirtual_ECommerce.Domain.Entities
{
    public class User : Entity, IAggregateRoot
    {
        public string Username { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public UserRole Role { get; private set; } // e.g., "Admin", "Customer"
        public ICollection<Order> Orders { get; private set; }
        public ShoppingCart ShoppingCart { get; private set; }

        public User(string username, string email, string passwordHash, UserRole role)
        {
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            Orders = new List<Order>();
            // ShoppingCart will be created separately
        }

        // For EF Core
        private User() { }

        public void UpdateUser(string username, string email, UserRole role)
        {
            Username = username;
            Email = email;
            Role = role;
        }

        public void UpdatePassword(string newPasswordHash)
        {
            PasswordHash = newPasswordHash;
        }
    }
}
