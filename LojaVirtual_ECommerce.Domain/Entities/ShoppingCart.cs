using LojaVirtual_ECommerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LojaVirtual_ECommerce.Domain.Entities
{
    public class ShoppingCart : Entity, IAggregateRoot
    {
        public Guid UserId { get; private set; }
        public User User { get; private set; }
        public ICollection<CartItem> Items { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public ShoppingCart(Guid userId)
        {
            UserId = userId;
            Items = new List<CartItem>();
            CreatedAt = DateTime.UtcNow;
        }

        // For EF Core
        private ShoppingCart() { }

        public void AddItem(Product product, int quantity)
        {
            var existingItem = Items.FirstOrDefault(item => item.ProductId == product.Id);
            if (existingItem != null)
            {
                existingItem.UpdateQuantity(existingItem.Quantity + quantity);
            }
            else
            {
                Items.Add(new CartItem(Id, product.Id, quantity, product.UnitPrice));
            }
        }

        public void RemoveItem(Guid productId)
        {
            var itemToRemove = Items.FirstOrDefault(item => item.ProductId == productId);
            if (itemToRemove != null)
            {
                Items.Remove(itemToRemove);
            }
        }

        public void UpdateItemQuantity(Guid productId, int quantity)
        {
            var existingItem = Items.FirstOrDefault(item => item.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.UpdateQuantity(quantity);
            }
        }

        public decimal GetTotalPrice()
        {
            return Items.Sum(item => item.UnitPrice * item.Quantity);
        }

        public void ClearCart()
        {
            Items.Clear();
        }
    }
}
