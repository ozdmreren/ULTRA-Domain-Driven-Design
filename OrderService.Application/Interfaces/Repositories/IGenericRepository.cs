using OrderService.Domain.SeedWork;
using System.Linq.Expressions;

namespace OrderService.Application.Interfaces.Repositories
{
    public interface IGenericRepository<T> : IRepository<T> where T : BaseEntity
    {
        T GetSingleAsync(Expression<Func<T, bool>> epxression, params Expression<Func<T, object>>[] includes);
        T Add(T entity);
        Task<T> AddAsync(T entity, CancellationToken cancellationToken = default(CancellationToken));
        bool Delete(Guid id);
        T GetById(Guid id, params Expression<Func<T, object>>[] includes);
        T GetById(Guid id);
        Task<T> GetByIdAsync(Guid id);
        T Select(params Expression<Func<T, object>>[] includes);
    }
}
