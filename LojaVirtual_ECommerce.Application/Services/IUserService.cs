using System.Threading.Tasks;
using LojaVirtual_ECommerce.Application.DTOs;

namespace LojaVirtual_ECommerce.Application.Services
{
    public interface IUserService
    {
        Task<UserDto> CreateUserAsync(CreateUserDto dto);
    }
}
