using LojaVirtual_ECommerce.Application.DTOs;

namespace LojaVirtual_ECommerce.Application.Services
{
    public interface IShoppingCartService
    {
        Task<ShoppingCartDto> GetByUserIdAsync(Guid userId);
        Task AddItemAsync(Guid userId, CartItemDto item);
        Task RemoveItemAsync(Guid userId, Guid productId);
        Task ClearCartAsync(Guid userId);
    }
}
