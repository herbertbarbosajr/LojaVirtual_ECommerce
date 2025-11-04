using LojaVirtual_ECommerce.Domain.Common;

namespace LojaVirtual_ECommerce.Domain.Entities
{
    public class Supplier : Entity, IAggregateRoot
    {
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string ContactInfo { get; private set; }

        public Supplier(string name, string email, string contactInfo)
        {
            Name = name;
            Email = email;
            ContactInfo = contactInfo;
        }

        // For EF Core
        private Supplier() { }
    }
}
