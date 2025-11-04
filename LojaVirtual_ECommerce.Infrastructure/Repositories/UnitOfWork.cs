using LojaVirtual_ECommerce.Domain.Entities;
using LojaVirtual_ECommerce.Domain.Interfaces;
using LojaVirtual_ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace LojaVirtual_ECommerce.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do padrão Unit of Work
    /// Coordena múltiplos repositórios e gerencia transações
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _transaction;

        // Repositórios lazy-loaded (só instancia quando usa)
        private IRepository<ShoppingCart> _shoppingCarts;
        private IRepository<Product> _products;
        private IRepository<User> _users;
        private IRepository<Order> _orders;
        private IRepository<Category> _categories;
        private IRepository<Supplier> _suppliers;
        private IRepository<CartItem> _cartItems;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IRepository<ShoppingCart> ShoppingCarts
        {
            get { return _shoppingCarts ??= new Repository<ShoppingCart>(_context); }
        }

        public IRepository<Product> Products
        {
            get { return _products ??= new Repository<Product>(_context); }
        }

        public IRepository<User> Users
        {
            get { return _users ??= new Repository<User>(_context); }
        }

        public IRepository<Order> Orders
        {
            get { return _orders ??= new Repository<Order>(_context); }
        }

        public IRepository<Category> Categories
        {
            get { return _categories ??= new Repository<Category>(_context); }
        }

        public IRepository<Supplier> Suppliers
        {
            get { return _suppliers ??= new Repository<Supplier>(_context); }
        }

        public IRepository<CartItem> CarItems
        {
            get { return _cartItems ??= new Repository<CartItem>(_context); }
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync()
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException("Transaction already started");
            }

            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();

                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync()
        {
            try
            {
                if (_transaction != null)
                {
                    await _transaction.RollbackAsync();
                }
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }

        public Task<int> SaveChangesAsync()
        {
            _context.SaveChanges();
            return Task.FromResult(0);

        }

        public Task CommitAsync()
        {
            _transaction.Commit();
            return Task.CompletedTask;
        }

        public Task RollbackAsync()
        {
            _transaction.Rollback();
            return Task.CompletedTask;
        }
    }
}
