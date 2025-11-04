using LojaVirtual_ECommerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LojaVirtual_ECommerce.Domain.Entities
{
    public class Order : Entity, IAggregateRoot
    {
        public Guid UserId { get; private set; }
        public User User { get; private set; }
        public DateTime OrderDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string Status { get; private set; } // e.g., "Pending", "Processing", "Shipped", "Delivered", "Cancelled"
        public ICollection<OrderItem> OrderItems { get; private set; }

        public Order(Guid userId, ICollection<CartItem> cartItems)
        {
            UserId = userId;
            OrderDate = DateTime.UtcNow;
            Status = "Pending";
            OrderItems = cartItems.Select(item => new OrderItem(Id, item.ProductId, item.Quantity, item.UnitPrice)).ToList();
            TotalAmount = OrderItems.Sum(item => item.UnitPrice * item.Quantity);
        }

        // For EF Core
        private Order() { }

        public void UpdateStatus(string newStatus)
        {
            Status = newStatus;
        }

        public void AddOrderItem(OrderItem item)
        {
            OrderItems.Add(item);
            RecalculateTotalAmount();
        }

        public void RemoveOrderItem(Guid orderItemId)
        {
            var itemToRemove = OrderItems.FirstOrDefault(item => item.Id == orderItemId);
            if (itemToRemove != null)
            {
                OrderItems.Remove(itemToRemove);
                RecalculateTotalAmount();
            }
        }

        private void RecalculateTotalAmount()
        {
            TotalAmount = OrderItems.Sum(item => item.UnitPrice * item.Quantity);
        }
    }
}
