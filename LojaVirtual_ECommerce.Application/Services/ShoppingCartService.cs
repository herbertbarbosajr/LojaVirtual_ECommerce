using LojaVirtual_ECommerce.Application.DTOs;
using LojaVirtual_ECommerce.Domain.Entities;
using LojaVirtual_ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace LojaVirtual_ECommerce.Application.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShoppingCartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ShoppingCartDto> GetByUserIdAsync(Guid userId)
        {
            var cart = await _unitOfWork.ShoppingCarts.Query()
                .AsNoTracking()
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return null;

            return new ShoppingCartDto
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Items = cart.Items.Select(i => new CartItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    ProductName = i.Product.Name
                }).ToList(),
                TotalPrice = cart.GetTotalPrice()
            };
        }

        public async Task AddItemAsync(Guid userId, CartItemDto item)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var cart = await GetOrCreateCartAsync(userId);
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                
                if (product == null)
                    throw new ArgumentException("Product not found");

                cart.AddItem(product, item.Quantity);
                await _unitOfWork.SaveChangesAsync();
                
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task RemoveItemAsync(Guid userId, Guid productId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var cart = await _unitOfWork.ShoppingCarts.Query()
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null)
                    return;

                cart.RemoveItem(productId);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task ClearCartAsync(Guid userId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var cart = await _unitOfWork.ShoppingCarts.Query()
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null)
                    return;

                cart.ClearCart();
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        private async Task<ShoppingCart> GetOrCreateCartAsync(Guid userId)
        {
            var cart = await _unitOfWork.ShoppingCarts.Query()
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new ShoppingCart(userId);
                await _unitOfWork.ShoppingCarts.AddAsync(cart);
            }

            return cart;
        }
    }
}