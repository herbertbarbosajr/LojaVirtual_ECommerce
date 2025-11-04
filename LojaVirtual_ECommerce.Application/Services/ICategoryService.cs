using System.Threading.Tasks;
using LojaVirtual_ECommerce.Application.DTOs;

namespace LojaVirtual_ECommerce.Application.Services
{
    public interface ICategoryService
    {
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto);
    }
}
