namespace OrderService.Domain.SeedWork
{
    public interface IUnitOfWork
    {
        public bool SaveEntities();
        public Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default(CancellationToken));
    }
}
