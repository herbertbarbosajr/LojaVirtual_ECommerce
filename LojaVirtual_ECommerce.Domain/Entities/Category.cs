using LojaVirtual_ECommerce.Domain.Common;
using System.Collections.Generic;

namespace LojaVirtual_ECommerce.Domain.Entities
{
    public class Category : Entity, IAggregateRoot
    {
        public string Name { get; private set; }
        public string ImageUrl { get; private set; }
        public ICollection<Product> Products { get; private set; }

        public Category(string name, string imageUrl)
        {
            Name = name;
            ImageUrl = imageUrl;
            Products = new List<Product>();
        }

        // For EF Core
        private Category() { }

        public void UpdateCategory(string name, string imageUrl)
        {
            Name = name;
            ImageUrl = imageUrl;
        }
    }
}
