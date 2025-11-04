using LojaVirtual_ECommerce.Application.DTOs;
using LojaVirtual_ECommerce.Application.Services;
using LojaVirtual_ECommerce.Domain.Entities;
using LojaVirtual_ECommerce.Domain.Interfaces;

namespace LojaVirtual_ECommerce.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
        {
            var user = new User(dto.Username, dto.Email, dto.PasswordHash, dto.Role);
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role
            };
        }
    }
}
