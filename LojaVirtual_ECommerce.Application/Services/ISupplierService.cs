using LojaVirtual_ECommerce.Application.DTOs;

namespace LojaVirtual_ECommerce.Application.Services
{
    public interface ISupplierService
    {
        Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto);
    }
}
