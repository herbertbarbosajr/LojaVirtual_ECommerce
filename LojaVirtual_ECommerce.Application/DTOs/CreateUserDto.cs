using LojaVirtual_ECommerce.Domain.Entities;

namespace LojaVirtual_ECommerce.Application.DTOs
{
    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Customer; // Default to Customer
    }
}
