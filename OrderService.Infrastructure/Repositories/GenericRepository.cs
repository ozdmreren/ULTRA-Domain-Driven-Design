using Microsoft.EntityFrameworkCore;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.SeedWork;
using OrderService.Infrastructure.Context;
using System.Linq.Expressions;

namespace OrderService.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly OrderDbContext context;
        public GenericRepository(OrderDbContext context)
        {
            this.context = context;
        }
        public IUnitOfWork UnitOfWork => context;

        public T Add(T entity)
        {
            var entityEntry = context.Set<T>().Add(entity);


            return entityEntry.Entity;
        }

        public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default(CancellationToken))
        {
            var entityEntry = await context.Set<T>().AddAsync(entity);

            return entityEntry.Entity;
        }

        public bool Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public T GetSingleAsync(Expression<Func<T, bool>> epxression, params Expression<Func<T, object>>[] includes)
        {
            throw new NotImplementedException();
        }
        public T GetById(Guid id)
        {
            var entity = context.Set<T>().Find(id) ?? throw new ArgumentNullException("There is no such a user");
            return entity;
        }
        public async Task<T> GetByIdAsync(Guid id)
        {
            var entity = await context.Set<T>().FindAsync(id) ?? throw new ArgumentNullException("There is no such a user");

            return entity;
        }
        public T GetById(Guid id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = context.Set<T>().AsQueryable();

            foreach (Expression<Func<T, object>> include in includes)
            {
                query.Include(include);
            }

            return query.FirstOrDefault() ?? throw new NullReferenceException(nameof(query));
        }
        public T Select(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = context.Set<T>().AsQueryable();
            foreach (var include in includes)
            {
                query.Include(include);
            }

            return query.FirstOrDefault();
        }
    }
}
