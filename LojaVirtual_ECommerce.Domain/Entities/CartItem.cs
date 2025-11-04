using LojaVirtual_ECommerce.Domain.Common;
using System;

namespace LojaVirtual_ECommerce.Domain.Entities
{
    public class CartItem : Entity
    {
        public Guid ShoppingCartId { get; private set; }
        public ShoppingCart ShoppingCart { get; private set; }
        public Guid ProductId { get; private set; }
        public Product Product { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }

        public CartItem(Guid shoppingCartId, Guid productId, int quantity, decimal unitPrice)
        {
            ShoppingCartId = shoppingCartId;
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        // For EF Core
        private CartItem() { }

        public void UpdateQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }
            Quantity = quantity;
        }
    }
}
