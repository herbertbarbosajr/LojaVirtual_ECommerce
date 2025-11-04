using LojaVirtual_ECommerce.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace LojaVirtual_ECommerce.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<ShoppingCart> ShoppingCarts { get; }
        IRepository<Product> Products { get; }
        IRepository<User> Users { get; }
        IRepository<Order> Orders { get; }
        IRepository<CartItem> CarItems { get; }
        IRepository<Category> Categories { get; }
        IRepository<Supplier> Suppliers { get; }
        
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
