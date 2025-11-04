using LojaVirtual_ECommerce.Domain.Common;
using System;
using System.Linq.Expressions;

namespace LojaVirtual_ECommerce.Domain.Interfaces
{
    public interface ISpecification<T> where T : Entity
    {
        Expression<Func<T, bool>> Criteria { get; }
        bool IsSatisfiedBy(T entity);
    }
}
