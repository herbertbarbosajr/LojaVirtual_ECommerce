using System;
using System.Threading.Tasks;
using LojaVirtual_ECommerce.Application.DTOs;

namespace LojaVirtual_ECommerce.Application.Services
{
    public interface IProductService
    {
        Task<ProductDto> CreateProductAsync(CreateProductDto dto);
    }
}
