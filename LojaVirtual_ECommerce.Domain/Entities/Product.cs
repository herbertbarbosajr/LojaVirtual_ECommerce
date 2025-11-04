using LojaVirtual_ECommerce.Domain.Common;
using System.Collections.Generic;

namespace LojaVirtual_ECommerce.Domain.Entities
{
    public class Product : Entity, IAggregateRoot
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int Stock { get; private set; }
        public string ImageUrl { get; private set; }
        public Guid CategoryId { get; private set; }
        public Category Category { get; private set; }

        public Product(string name, string description, decimal unitPrice, int stock, string imageUrl, Guid categoryId)
        {
            Name = name;
            Description = description;
            UnitPrice = unitPrice;
            Stock = stock;
            ImageUrl = imageUrl;
            CategoryId = categoryId;
        }

        // For EF Core
        private Product() { }

        public void UpdateProduct(string name, string description, decimal unitPrice, int stock, string imageUrl, Guid categoryId)
        {
            Name = name;
            Description = description;
            UnitPrice = unitPrice;
            Stock = stock;
            ImageUrl = imageUrl;
            CategoryId = categoryId;
        }

        public void DecreaseStock(int quantity)
        {
            if (Stock < quantity)
            {
                throw new System.Exception("Not enough stock available.");
            }
            Stock -= quantity;
        }

        public void IncreaseStock(int quantity)
        {
            Stock += quantity;
        }
    }
}
