using LojaVirtual_ECommerce.Application.DTOs;
using LojaVirtual_ECommerce.Application.Services;
using LojaVirtual_ECommerce.Domain.Entities;
using LojaVirtual_ECommerce.Domain.Interfaces;

namespace LojaVirtual_ECommerce.Infrastructure.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IRepository<ShoppingCart> _shoppingCartRepository;
        private readonly IRepository<Product> _productRepository;

        public ShoppingCartService(IRepository<ShoppingCart> shoppingCartRepository, IRepository<Product> productRepository)
        {
            _shoppingCartRepository = shoppingCartRepository;
            _productRepository = productRepository;
        }

        public async Task<ShoppingCartDto> GetByUserIdAsync(Guid userId)
        {
            var cart = await _shoppingCartRepository.FindAsync(c => c.UserId == userId);
            var cartEntity = cart.FirstOrDefault();
            if (cartEntity == null) return null;

            var cartDto = new ShoppingCartDto
            {
                Id = cartEntity.Id,
                UserId = cartEntity.UserId,
                Items = cartEntity.Items.Select(i => new CartItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? "",
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            return cartDto;
        }

        public async Task AddItemAsync(Guid userId, CartItemDto dto)
        {
            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product == null) throw new Exception("Produto não encontrado.");

            var cart = await _shoppingCartRepository.FindAsync(c => c.UserId == userId);
            var cartEntity = cart.FirstOrDefault();
            if (cartEntity == null)
            {
                cartEntity = new ShoppingCart(userId);
                await _shoppingCartRepository.AddAsync(cartEntity);
            }

            var existingItem = cartEntity.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
            if (existingItem != null)
            {
                existingItem.UpdateQuantity(existingItem.Quantity + dto.Quantity);
            }
            else
            {
                var newItem = new CartItem(cartEntity.Id, dto.ProductId, dto.Quantity, product.UnitPrice);
                cartEntity.Items.Add(newItem);
            }

            await _shoppingCartRepository.UpdateAsync(cartEntity);
        }

        public async Task RemoveItemAsync(Guid userId, Guid productId)
        {
            var cart = await _shoppingCartRepository.FindAsync(c => c.UserId == userId);
            var cartEntity = cart.FirstOrDefault();
            if (cartEntity == null) return;

            var item = cartEntity.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                cartEntity.Items.Remove(item);
                await _shoppingCartRepository.UpdateAsync(cartEntity);
            }
        }

        public async Task ClearCartAsync(Guid userId)
        {
            var cart = await _shoppingCartRepository.FindAsync(c => c.UserId == userId);
            var cartEntity = cart.FirstOrDefault();
            if (cartEntity == null) return;

            cartEntity.ClearCart();
            await _shoppingCartRepository.UpdateAsync(cartEntity);
        }
    }
}
