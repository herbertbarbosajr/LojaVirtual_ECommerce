using LojaVirtual_ECommerce.Application.DTOs;
using LojaVirtual_ECommerce.Application.Services;
using LojaVirtual_ECommerce.Domain.Entities;
using LojaVirtual_ECommerce.Domain.Interfaces;

namespace LojaVirtual_ECommerce.Infrastructure.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto)
        {
            var supplier = new Supplier(dto.Name, dto.Email, dto.ContactInfo);
            await _unitOfWork.Suppliers.AddAsync(supplier);
            await _unitOfWork.SaveChangesAsync();

            return new SupplierDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Email = supplier.Email,
                ContactInfo = supplier.ContactInfo
            };
        }
    }
}
